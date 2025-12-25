using BookFair.Console.Controllers;
using BookFair.Core.DAO;

namespace BookFair.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            AddressDAO addressDao = new AddressDAO();
            AuthorDAO authorDao = new AuthorDAO(addressDao);
            BookDAO bookDao = new BookDAO(authorDao);

            AddressController addressController = new AddressController(addressDao);
            AuthorController authorController = new AuthorController(authorDao, addressDao);
            BookController bookController = new BookController(bookDao, authorDao);
           
            addressController.RunMenu();


            authorController.RunMenu();
            bookController.RunMenu();
        }
    }
}
