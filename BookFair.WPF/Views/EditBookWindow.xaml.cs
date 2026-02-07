using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.WPF.DTO;

namespace BookFair.WPF.views
{
    public partial class EditBookWindow : Window
    {
        public BookDTO Book { get; set; }

        public List<Publisher> Publishers { get; set; }
        public ObservableCollection<AuthorSelectDTO> AuthorsSelect { get; set; }

        private readonly BookDAO bookDAO;
        private readonly AuthorDAO authorDAO;
        private readonly PublisherDAO publisherDAO;
        private readonly AuthorBookDAO authorBookDAO;

        private readonly int _bookId;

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
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Book.IsValid)
            {
                MessageBox.Show("Knjiga ne moze biti izmenjena. Nisu sva polja validno popunjena.");
                return;
            }

            var selectedAuthors = AuthorsSelect.Where(x => x.IsSelected).Select(x => x.Author).ToList();
            if (selectedAuthors.Count == 0)
            {
                MessageBox.Show("Knjiga ne moze biti izmenjena. Morate izabrati bar jednog autora.");
                return;
            }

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
    }
}
