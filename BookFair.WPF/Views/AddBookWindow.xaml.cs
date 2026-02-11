using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.WPF.DTO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookFair.WPF.views
{
    public partial class AddBookWindow : Window, INotifyPropertyChanged
    {
        public BookDTO Book { get; set; }

        public List<Publisher> Publishers { get; set; }
        public ObservableCollection<AuthorSelectDTO> AuthorsSelect { get; set; }

        private readonly BookDAO bookDAO;
        private readonly AuthorDAO authorDAO;
        private readonly PublisherDAO publisherDAO;
        private readonly AuthorBookDAO authorBookDAO;

        public bool HasSelectedAuthor => AuthorsSelect != null && AuthorsSelect.Any(x => x.IsSelected);
        public bool CanConfirm => Book != null && Book.IsValid && HasSelectedAuthor;
        public Visibility AuthorSelectionErrorVisibility => HasSelectedAuthor ? Visibility.Collapsed : Visibility.Visible;

        public AddBookWindow(BookDAO bookDAO, AuthorDAO authorDAO, PublisherDAO publisherDAO, AuthorBookDAO authorBookDAO)
        {
            InitializeComponent();
            DataContext = this;

            Book = new BookDTO();

            this.bookDAO = bookDAO;
            this.authorDAO = authorDAO;
            this.publisherDAO = publisherDAO;
            this.authorBookDAO = authorBookDAO;

            Publishers = publisherDAO.GetAllPublishers();

            var authors = authorDAO.GetAllAuthors();
            AuthorsSelect = new ObservableCollection<AuthorSelectDTO>(
                authors.Select(a => new AuthorSelectDTO(a, false))
            );

            // NEW: osvezi CanConfirm kad se menjaju polja knjige (IsValid se menja)
            Book.PropertyChanged += (_, __) => RefreshConfirmState();

            // NEW: osvezi CanConfirm kad se cekiraju autori
            foreach (var item in AuthorsSelect)
                item.PropertyChanged += AuthorsSelectItem_PropertyChanged;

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
            // Safety-net (UI vec ne dozvoljava klik kad nije validno)
            if (!Book.IsValid || !HasSelectedAuthor)
                return;

            var selectedAuthors = AuthorsSelect.Where(x => x.IsSelected).Select(x => x.Author).ToList();

            // 1) dodaj knjigu
            var b = bookDAO.AddBook(Book.ToBook());

            // 2) dodaj M:N veze (SVI izabrani autori)
            foreach (var a in selectedAuthors)
                authorBookDAO.Add(new AuthorBook(a.Id, b.Id));

            // 3) osvezi vezane objekte u knjizi (autori + izdavac)
            bookDAO.SyncAuthors(b);
            bookDAO.SyncPublisher(b);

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
