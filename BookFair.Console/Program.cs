using BookFair.Console.Controllers;
using BookFair.Core.DAO;

namespace BookFair.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            AddressDAO addressDao = new AddressDAO();
            AddressController addressController = new AddressController(addressDao);
            addressController.RunMenu();

            AuthorDAO authorDao = new AuthorDAO(addressDao);
            AuthorController authorController = new AuthorController(authorDao, addressDao);
            authorController.RunMenu();
        }
    }
}
