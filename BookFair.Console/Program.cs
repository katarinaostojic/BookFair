using BookFair.Console.Controllers;
using BookFair.Core.Controllers;
using BookFair.Core.DAO;

namespace BookFair.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            AddressDAO addressDao = new AddressDAO();
            AuthorBookDAO authorBookDao = new AuthorBookDAO();
            AuthorDAO authorDao = new AuthorDAO(addressDao);
            PublisherDAO publisherDao = new PublisherDAO(authorDao);
            BookDAO bookDao = new BookDAO(authorDao, authorBookDao, publisherDao);
            VisitorDAO visitorDao = new VisitorDAO(addressDao);
            PurchaseDAO purchaseDao = new PurchaseDAO(visitorDao, bookDao);
            VisitorBookDAO visitorBookDao = new VisitorBookDAO();

            var coreVisitorController = new VisitorController(visitorDao, addressDao, visitorBookDao, purchaseDao, bookDao);

            coreVisitorController.BindPurchasesAndCalculateScores(purchaseDao.getAllPurchases());
            coreVisitorController.BindBooksToVisitors(purchaseDao.getAllPurchases());

            // za prikazivanje u publisheru authora i booka
            var sveKupovine = purchaseDao.getAllPurchases();
            var sveKnjige = bookDao.GetAllBooks();

            coreVisitorController.BindPurchasesAndCalculateScores(sveKupovine);
            coreVisitorController.BindBooksToVisitors(sveKupovine);

            publisherDao.BindBooksAndAuthors(sveKnjige);


            AddressController addressController = new AddressController(addressDao);
            AuthorCController authorController = new AuthorCController(authorDao, addressDao, authorBookDao, bookDao);
            BookCController bookController = new BookCController(bookDao, authorDao, authorBookDao, publisherDao);
            VisitorCController visitorController = new VisitorCController(visitorDao, addressDao, visitorBookDao, bookDao);
            PublisherCController publisherController = new PublisherCController(publisherDao, authorDao, bookDao);
            PurchaseController purchaseController = new PurchaseController(purchaseDao, visitorDao, bookDao);

            while (true)
            {
                System.Console.WriteLine("\nSelect an option: ");
                System.Console.WriteLine("1: Addresses");
                System.Console.WriteLine("2: Authors");
                System.Console.WriteLine("3: Books");
                System.Console.WriteLine("4: Visitors");   
                System.Console.WriteLine("5: Publishers"); 
                System.Console.WriteLine("6: Purchases");  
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
                    case "4":
                        visitorController.RunMenu();
                        break;
                    case "5":
                        publisherController.RunMenu();
                        break;
                    case "6":
                        purchaseController.RunMenu();
                        break;
                    default:
                        System.Console.WriteLine("Invalid option, try again.");
                        break;
                }
            }
        }
    }
}