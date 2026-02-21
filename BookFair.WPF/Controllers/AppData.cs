using BookFair.Core.DAO;
using BookFair.Core.Controllers;

namespace BookFair.WPF.Controllers
{
    public class AppData
    {
        // Ne koristi view
        private AddressDAO AddressDAO { get; }
        private AuthorDAO AuthorDAO { get; }
        private AuthorBookDAO AuthorBookDAO { get; }
        private PublisherDAO PublisherDAO { get; }
        private BookDAO BookDAO { get; }
        private VisitorDAO VisitorDAO { get; }
        private PurchaseDAO PurchaseDAO { get; }
        public VisitorBookDAO VisitorBookDAO { get; }

        // View koristi
        public AuthorController AuthorController { get; }
        public BookController BookController { get; }
        public VisitorController VisitorController { get; }

        public AppData()
        {
            AddressDAO = new AddressDAO();
            AuthorDAO = new AuthorDAO(AddressDAO);

            VisitorDAO = new VisitorDAO(AddressDAO);

            AuthorBookDAO = new AuthorBookDAO();
            PublisherDAO = new PublisherDAO(AuthorDAO);

            BookDAO = new BookDAO(AuthorDAO, AuthorBookDAO, PublisherDAO);
            PublisherDAO.SetBookDAO(BookDAO);

            PurchaseDAO = new PurchaseDAO(VisitorDAO, BookDAO);
            VisitorBookDAO = new VisitorBookDAO();

            AuthorController = new AuthorController(AuthorDAO, AddressDAO, AuthorBookDAO, PublisherDAO, BookDAO);
            BookController = new BookController(BookDAO, AuthorDAO, PublisherDAO, AuthorBookDAO, VisitorBookDAO, PurchaseDAO);
            VisitorController = new VisitorController(VisitorDAO, AddressDAO, VisitorBookDAO, PurchaseDAO, BookDAO);
        }
    }
}