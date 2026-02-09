using BookFair.Core.DAO;

namespace BookFair.WPF.Controllers
{
    public class AppData
    {
        public AddressDAO AddressDAO { get; }
        public AuthorDAO AuthorDAO { get; }
        public AuthorBookDAO AuthorBookDAO { get; }
        public PublisherDAO PublisherDAO { get; }
        public BookDAO BookDAO { get; }

        public AppData()
        {
            AddressDAO = new AddressDAO();
            AuthorDAO = new AuthorDAO(AddressDAO);

            AuthorBookDAO = new AuthorBookDAO();
            PublisherDAO = new PublisherDAO(AuthorDAO);

            BookDAO = new BookDAO(AuthorDAO, AuthorBookDAO, PublisherDAO);
            PublisherDAO.SetBookDAO(BookDAO);
        }
    }
}
