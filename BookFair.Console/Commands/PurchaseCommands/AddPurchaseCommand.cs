using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PurchaseCommands
{
    public class AddPurchaseCommand
    {
        private readonly PurchaseDAO _purchaseDao;
        private readonly VisitorDAO _visitorDao;
        private readonly BookDAO _bookDao;

        public AddPurchaseCommand(PurchaseDAO purchaseDao, VisitorDAO visitorDao, BookDAO bookDao)
        {
            _purchaseDao = purchaseDao;
            _visitorDao = visitorDao;
            _bookDao = bookDao;
        }

        public void Execute()
        {
            System.Console.WriteLine("\n--- ADD NEW PURCHASE ---");

            //Izbor Posetioca
            System.Console.WriteLine("\nAvailable Visitors:");
            foreach (var v in _visitorDao.getAllVisitors())
            {
                System.Console.WriteLine($"{v.Id}: {v.FirstName} {v.LastName}");
            }
            System.Console.Write("Enter Visitor ID: ");
            int visitorId = int.Parse(System.Console.ReadLine() ?? "0");
            Visitor? visitor = _visitorDao.getVisitorId(visitorId);

            //Izbor Knjige
            System.Console.WriteLine("\nAvailable Books:");
            foreach (var b in _bookDao.GetAllBooks())
            {
                System.Console.WriteLine($"{b.Id}: {b.Title} (Price: {b.Price})");
            }
            System.Console.Write("Enter Book ID: ");
            int bookId = int.Parse(System.Console.ReadLine() ?? "0");
            Book? book = _bookDao.GetBookId(bookId);

            if (visitor == null || book == null)
            {
                System.Console.WriteLine("Error: Visitor or Book not found!");
                return;
            }


            //System.Console.Write("Purchase Date (yyyy-mm-dd) [Enter for today]: ");
            //string dateInput = System.Console.ReadLine() ?? "";
            //DateTime date = string.IsNullOrEmpty(dateInput) ? DateTime.Now : DateTime.Parse(dateInput);

            DateOnly dob;
            while (true)
            {
                System.Console.Write("Purchase Date (yyyy-mm-dd): ");
                string input = System.Console.ReadLine() ?? "";
                if (DateOnly.TryParse(input, out dob) && dob <= DateOnly.FromDateTime(DateTime.Now))
                {
                    break;
                }
                System.Console.WriteLine("Invalid date! Format must be yyyy-mm-dd and cannot be in the future.");
            }

            int rating;
            bool isValidRating;
            do
            {
                System.Console.Write("Rating (1-5): ");
                isValidRating = int.TryParse(System.Console.ReadLine(), out rating);

                if (!isValidRating || rating < 1 || rating > 5)
                {
                    System.Console.WriteLine("Invalid input! Please enter a whole number between 1 and 5.");
                    isValidRating = false; 
                }
            } while (!isValidRating);

            System.Console.Write("Comment: ");
            string comment = System.Console.ReadLine() ?? "";


            Purchase newPurchase = new Purchase(visitorId, bookId, dob, rating, comment);
            _purchaseDao.AddPurchase(newPurchase);

            _visitorDao.BindPurchasesAndCalculateScores(_purchaseDao.getAllPurchases());

            System.Console.WriteLine("\nSuccessfully saved Purchase!");
        }
    }
}
