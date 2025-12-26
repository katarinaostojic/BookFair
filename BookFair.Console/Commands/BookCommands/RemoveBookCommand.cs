using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.BookCommands;

public class RemoveBookCommand
{
    private readonly BookDAO _bookDao;
    private readonly AuthorBookDAO _authorBookDao;

    public RemoveBookCommand(BookDAO bookDao, AuthorBookDAO authorBookDao)
    {
        _bookDao = bookDao;
        _authorBookDao = authorBookDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter Book ID to remove: ");
        string input = System.Console.ReadLine() ?? "";

        if (int.TryParse(input, out int id))
        {
            _authorBookDao.RemoveByBookId(id);

            Book? removedBook = _bookDao.RemoveBook(id);

            if (removedBook != null)
            {
                System.Console.WriteLine($"Book '{removedBook.Title}' and its author links were successfully removed.");
            }
            else
            {
                System.Console.WriteLine("Book with that ID not found.");
            }
        }
        else
        {
            System.Console.WriteLine("Invalid ID. Please enter a numeric value.");
        }
    }
}