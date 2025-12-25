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

            while (true)
            {
                System.Console.WriteLine("\nSelect an option: ");
                System.Console.WriteLine("1: Addresses");
                System.Console.WriteLine("2: Authors");
                System.Console.WriteLine("3: Books");
                System.Console.WriteLine("0: Exit");

                string input = System.Console.ReadLine() ?? "0";

                if (input == "0") break;

                switch (input)
                {
                    case "1":
                        addressController.RunMenu();
                        break;
                    case "2":
                        authorController.RunMenu();
                        break;
                    case "3":
                        bookController.RunMenu();
                        break;
                }
            }
        }
    }
}