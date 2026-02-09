using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.WPF.DTO;

namespace BookFair.WPF.views
{
    public partial class EditBookWindow : Window, INotifyPropertyChanged
    {
        public BookDTO Book { get; set; }

        public List<Publisher> Publishers { get; set; }
        public ObservableCollection<AuthorSelectDTO> AuthorsSelect { get; set; }

        private readonly BookDAO bookDAO;
        private readonly AuthorDAO authorDAO;
        private readonly PublisherDAO publisherDAO;
        private readonly AuthorBookDAO authorBookDAO;

        private readonly int _bookId;

        // kontrola potvrde i poruka za kad nema selectovanih autora
        public bool HasSelectedAuthor => AuthorsSelect != null && AuthorsSelect.Any(x => x.IsSelected);

        public bool CanConfirm => Book != null && Book.IsValid && HasSelectedAuthor;

        public Visibility AuthorSelectionErrorVisibility =>
            HasSelectedAuthor ? Visibility.Collapsed : Visibility.Visible;

        public EditBookWindow(BookDAO bookDAO, AuthorDAO authorDAO, PublisherDAO publisherDAO, AuthorBookDAO authorBookDAO, Book selectedBook)
        {
            InitializeComponent();
            DataContext = this;

            this.bookDAO = bookDAO;
            this.authorDAO = authorDAO;
            this.publisherDAO = publisherDAO;
            this.authorBookDAO = authorBookDAO;

            _bookId = selectedBook.Id;

            Book = new BookDTO(selectedBook);
            Publishers = publisherDAO.GetAllPublishers();

            // preselektuj postojece autore knjige
            var existingIds = selectedBook.Authors.Select(a => a.Id).ToHashSet();

            var authors = authorDAO.GetAllAuthors();
            AuthorsSelect = new ObservableCollection<AuthorSelectDTO>(
                authors.Select(a => new AuthorSelectDTO(a, existingIds.Contains(a.Id)))
            );

            // kad god se promeni validnost Book-a ili selekcija autora, osvezi CanConfirm i poruku
            if (Book is INotifyPropertyChanged npcBook)
            {
                npcBook.PropertyChanged += (sender, e) =>
                {
                    RefreshConfirmState();
                };
            }

            foreach (var item in AuthorsSelect)
            {
                if (item is INotifyPropertyChanged npcItem)
                    npcItem.PropertyChanged += AuthorsSelectItem_PropertyChanged;
            }

            RefreshConfirmState();
        }

        private void AuthorsSelectItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AuthorSelectDTO.IsSelected))
                RefreshConfirmState();
        }

        private void RefreshConfirmState()
        {
            OnPropertyChanged(nameof(HasSelectedAuthor));
            OnPropertyChanged(nameof(CanConfirm));
            OnPropertyChanged(nameof(AuthorSelectionErrorVisibility));
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Book.IsValid || !HasSelectedAuthor)
                return;

            var selectedAuthors = AuthorsSelect.Where(x => x.IsSelected).Select(x => x.Author).ToList();

            // 1) update knjige (isti ID)
            var updated = Book.ToBook();
            updated.Id = _bookId;

            bookDAO.UpdateBook(updated);

            // 2) update M:N veze: obrisi sve veze za knjigu pa upisi nove
            authorBookDAO.RemoveByBookId(_bookId);
            foreach (var a in selectedAuthors)
                authorBookDAO.Add(new AuthorBook(a.Id, _bookId));

            // 3) sync
            bookDAO.SyncAuthors(updated);
            bookDAO.SyncPublisher(updated);

            Close();
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
