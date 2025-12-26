using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.VisitorCommands
{
    public class ShowVisitorCommand
    {
        private readonly VisitorDAO _visitorDAO;
        private readonly BookDAO _bookDAO;
        private readonly VisitorBookDAO _visitorBookDAO;

        public ShowVisitorCommand(VisitorDAO visitorDAO, BookDAO bookDAO, VisitorBookDAO visitorBookDAO)
        {
            _visitorDAO = visitorDAO;
            _bookDAO = bookDAO;
            _visitorBookDAO = visitorBookDAO;
        }

        public void Execute()
        {
            var visitors = _visitorDAO.getAllVisitors();
            if (visitors.Count == 0)
            {
                System.Console.WriteLine("No visitors found in the system.");
                return;
            }

            System.Console.WriteLine("\n--- VISITOR LIST ---");
            foreach (var visitor in visitors)
            {
                var allRelations = _visitorBookDAO.GetAll();
                var bookIds = allRelations
                    .Where(vb => vb.VisitorId == visitor.Id)
                    .Select(vb => vb.BookId)
                    .ToList();

                List<string> bookTitles = new List<string>();
                foreach (int bId in bookIds)
                {
                    var book = _bookDAO.GetBookId(bId);
                    if (book != null) bookTitles.Add(book.Title);
                }

                System.Console.Write(visitor.ToString());

                if (bookTitles.Count > 0)
                {
                    System.Console.WriteLine(string.Join(", ", bookTitles));
                }
                else
                {
                    System.Console.WriteLine("This visitor has no books in their wishlist/purchases.");
                }

                System.Console.WriteLine("-----------------------");
            }
        }
    }
}
