using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PurchaseCommands
{
    public class UpdatePurchaseCommand
    {
        private readonly PurchaseDAO _purchaseDao;
        private readonly VisitorDAO _visitorDao;
        private readonly BookDAO _bookDao;

        public UpdatePurchaseCommand(PurchaseDAO purchaseDao, VisitorDAO visitorDao, BookDAO bookDao)
        {
            _purchaseDao = purchaseDao;
            _visitorDao = visitorDao;
            _bookDao = bookDao;
        }

        public void Execute()
        {
            System.Console.Write("Enter Purchase ID to update: ");
            string inputId = System.Console.ReadLine() ?? "";

            int id;
            if (int.TryParse(inputId, out id))
            {
                Purchase? old = _purchaseDao.getPurchaseId(id);

                if (old == null)
                {
                    System.Console.WriteLine("Purchase not found.");
                    return;
                }

                System.Console.WriteLine("Enter new info (or press Enter to keep old):");

                // Izmena Visitor-a
                System.Console.WriteLine("\nAvailable Visitors:");
                foreach (var v in _visitorDao.getAllVisitors())
                {
                    System.Console.WriteLine($"{v.Id}: {v.FirstName} {v.LastName}");
                }
                System.Console.Write($"New Visitor ID [{old.VisitorId}]: ");
                string vIdInput = System.Console.ReadLine() ?? "";
                int vId = string.IsNullOrEmpty(vIdInput) ? old.VisitorId : int.Parse(vIdInput);
                Visitor? visitor = _visitorDao.getVisitorId(vId);

                // Izmena Knjige
                System.Console.WriteLine("\nAvailable Books:");
                foreach (var b in _bookDao.GetAllBooks())
                {
                    System.Console.WriteLine($"{b.Id}: {b.Title}");
                }
                System.Console.Write($"New Book ID [{old.BookId}]: ");
                string bIdInput = System.Console.ReadLine() ?? "";
                int bId = string.IsNullOrEmpty(bIdInput) ? old.BookId : int.Parse(bIdInput);
                Book? book = _bookDao.GetBookId(bId);


                //System.Console.Write($"New Date [{old.PurchaseDate:yyyy-MM-dd}]: ");
                //string dateInput = System.Console.ReadLine() ?? "";
                //DateTime date = string.IsNullOrEmpty(dateInput) ? old.PurchaseDate : DateOnly.Parse(dateInput);


                DateOnly dob = old.PurchaseDate;
                while (true)
                {
                    System.Console.Write($"New Date of Birth [{old.PurchaseDate:yyyy-MM-dd}]: ");
                    string dobInput = System.Console.ReadLine() ?? "";
                    if (string.IsNullOrEmpty(dobInput)) break;

                    if (DateOnly.TryParse(dobInput, out DateOnly newDob) && newDob <= DateOnly.FromDateTime(DateTime.Now))
                    {
                        dob = newDob;
                        break;
                    }
                    System.Console.WriteLine("Invalid format! Use yyyy-mm-dd and avoid future dates.");
                }


                //System.Console.Write($"New Rating [{old.Rating}]: ");
                //string ratingInput = System.Console.ReadLine() ?? "";
                //int rating = string.IsNullOrEmpty(ratingInput) ? old.Rating : int.Parse(ratingInput);

                int rating = old.Rating;
                while (true)
                {
                    System.Console.Write($"New Rating (1-5) [{old.Rating}]: ");
                    string ratingInput = System.Console.ReadLine() ?? "";

                    // Ako je Enter, ostaje stari rejting
                    if (string.IsNullOrEmpty(ratingInput)) break;

                    if (int.TryParse(ratingInput, out int newRating) && newRating >= 1 && newRating <= 5)
                    {
                        rating = newRating;
                        break;
                    }
                    System.Console.WriteLine("Invalid input! Please enter a whole number between 1 and 5.");
                }


                System.Console.Write($"New Comment [{old.Comment}]: ");
                string comment = System.Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(comment)) { comment = old.Comment; }

                if (visitor != null && book != null)
                {
                    _purchaseDao.EditPurchase(id, visitor.Id, book.Id, dob, rating, comment);
                    System.Console.WriteLine("Purchase updated!");
                }
                else
                {
                    System.Console.WriteLine("Update failed: Invalid Visitor or Book ID.");
                }
            }
            else
            {
                System.Console.WriteLine("Invalid ID format.");
            }
        }
    }
}
