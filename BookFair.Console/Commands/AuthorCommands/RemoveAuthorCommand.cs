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
    private readonly AuthorBookDAO _authorBookDao;

    public RemoveAuthorCommand(AuthorDAO authorDao, AuthorBookDAO authorBookDao)
    {
        _authorDao = authorDao;
        _authorBookDao = authorBookDao;
    }

    public void Execute()
    {
        System.Console.Write("Enter Author ID to remove: ");
        string input = System.Console.ReadLine() ?? "";

        if (int.TryParse(input, out int id))
        {
            _authorBookDao.RemoveByAuthorId(id);

            Author? removedAuthor = _authorDao.RemoveAuthor(id);

            if (removedAuthor != null)
            {
                System.Console.WriteLine($"Author '{removedAuthor.FirstName} {removedAuthor.LastName}' and all their book links were successfully removed.");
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