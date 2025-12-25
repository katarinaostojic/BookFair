using BookFair.Core.DAO;
using System;

namespace BookFair.Console.Commands.BookCommands;

public class ShowBooksCommand
{
    private readonly BookDAO _bookDao;

    public ShowBooksCommand(BookDAO bookDao)
    {
        _bookDao = bookDao;
    }

    public void Execute()
    {
        var books = _bookDao.GetAllBooks();
        if (books.Count == 0)
        {
            System.Console.WriteLine("No books found in the database.");
            return;
        }

        System.Console.WriteLine("\n--- BOOK LIST ---");
        foreach (var book in books)
        {
            System.Console.WriteLine(book.ToString());
            System.Console.WriteLine("-----------------------");
        }
    }
}