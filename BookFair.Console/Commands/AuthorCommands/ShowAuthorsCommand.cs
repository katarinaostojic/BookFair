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

    public ShowAuthorsCommand(AuthorDAO authorDAO)
    {
        _authorDAO = authorDAO;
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
            System.Console.WriteLine(author.ToString());
            System.Console.WriteLine("-----------------------");
        }
    }
}