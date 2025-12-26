using BookFair.Core.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.AuthorCommands;

public class ShowAuthorsCommand
{
    private readonly AuthorDAO _authorDAO;
    private readonly BookDAO _bookDAO;
    private readonly AuthorBookDAO _authorBookDAO;

    public ShowAuthorsCommand(AuthorDAO authorDAO, BookDAO bookDAO, AuthorBookDAO authorBookDAO)
    {
        _authorDAO = authorDAO;
        _bookDAO = bookDAO;
        _authorBookDAO = authorBookDAO;
    }

    public void Execute()
    {
        var authors = _authorDAO.GetAllAuthors();
        if (authors.Count == 0)
        {
            System.Console.WriteLine("No authors found in the system.");
            return;
        }

        System.Console.WriteLine("\n--- AUTHOR LIST ---");
        foreach (var author in authors)
        {
            var allRelations = _authorBookDAO.GetAll();
            var bookIds = allRelations
                .Where(ab => ab.AuthorId == author.Id)
                .Select(ab => ab.BookId)
                .ToList();

            List<string> bookTitles = new List<string>();
            foreach (int bId in bookIds)
            {
                var book = _bookDAO.GetBookId(bId);
                if (book != null) bookTitles.Add(book.Title);
            }

            System.Console.Write(author.ToString());

            if (bookTitles.Count > 0)
            {
                System.Console.WriteLine(string.Join(", ", bookTitles));
            }
            else
            {
                System.Console.WriteLine("This author has written no books.");
            }

            System.Console.WriteLine("-----------------------");
        }
    }
}