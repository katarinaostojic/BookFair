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

    public RemoveBookCommand(BookDAO bookDao)
    {
        _bookDao = bookDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter Book ID to remove: ");
        string input = System.Console.ReadLine() ?? "";

        int id;
        bool isNumber = int.TryParse(input, out id);

        if (isNumber)
        {
            Book? removedBook = _bookDao.RemoveBook(id);

            if (removedBook != null)
            {
                System.Console.WriteLine("Book successfully removed.");
            }
            else
            {
                System.Console.WriteLine("Book with that ID not found.");
            }
        }
        else
        {
            System.Console.WriteLine("Invalid ID. Please enter a number.");
        }
    }
}