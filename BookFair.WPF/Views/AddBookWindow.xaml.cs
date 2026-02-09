using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.WPF.DTO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace BookFair.WPF.views
{
    public partial class AddBookWindow : Window
    {
        public BookDTO Book { get; set; }

        public List<Publisher> Publishers { get; set; }
        public ObservableCollection<AuthorSelectDTO> AuthorsSelect { get; set; }

        private readonly BookDAO bookDAO;
        private readonly AuthorDAO authorDAO;
        private readonly PublisherDAO publisherDAO;
        private readonly AuthorBookDAO authorBookDAO;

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
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Book.IsValid)
            {
                MessageBox.Show("Knjiga ne moze biti dodata. Nisu sva polja validno popunjena.");
                return;
            }

            var selectedAuthors = AuthorsSelect.Where(x => x.IsSelected).Select(x => x.Author).ToList();
            if (selectedAuthors.Count == 0)
            {
                MessageBox.Show("Knjiga ne moze biti dodata. Morate izabrati bar jednog autora.");
                return;
            }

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
    }
}
