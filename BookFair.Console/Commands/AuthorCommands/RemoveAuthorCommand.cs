using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.AuthorCommands;

public class RemoveAuthorCommand
{
    private readonly AuthorDAO _authorDao;

    public RemoveAuthorCommand(AuthorDAO authorDao)
    {
        _authorDao = authorDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter Author ID to remove: ");
        string input = System.Console.ReadLine() ?? "";

        int id;
        bool isNumber = int.TryParse(input, out id);

        if (isNumber)
        {
            Author? removedAuthor = _authorDao.RemoveAuthor(id);

            if (removedAuthor != null)
            {
                System.Console.WriteLine("Author successfully removed.");
            }
            else
            {
                System.Console.WriteLine("Author with that ID not found.");
            }
        }
        else
        {
            System.Console.WriteLine("Invalid ID. Please enter a number.");
        }
    }
}