using BookFair.Core.DAO;
using BookFair.Console.Commands.AuthorCommands;
using System;

namespace BookFair.Console.Controllers;

public class AuthorCController
{
    private readonly AuthorDAO _authorDao;
    private readonly AddressDAO _addressDao;
    private readonly AuthorBookDAO _authorBookDao;
    private readonly BookDAO _bookDao;

    private readonly AddAuthorCommand _addCommand;
    private readonly ShowAuthorsCommand _showCommand;
    private readonly RemoveAuthorCommand _removeCommand;
    private readonly UpdateAuthorCommand _updateCommand;

    public AuthorCController(AuthorDAO authorDao, AddressDAO addressDao, AuthorBookDAO authorBookDao, BookDAO bookDao)
    {
        _authorDao = authorDao;
        _addressDao = addressDao;
        _authorBookDao = authorBookDao;
        _bookDao = bookDao;

        _addCommand = new AddAuthorCommand(_authorDao, _addressDao);
        _showCommand = new ShowAuthorsCommand(_authorDao, _bookDao, _authorBookDao);
        _removeCommand = new RemoveAuthorCommand(_authorDao, _authorBookDao);
        _updateCommand = new UpdateAuthorCommand(_authorDao, _addressDao);
    }

    public void RunMenu()
    {
        bool exit = false;
        while (!exit)
        {
            System.Console.WriteLine("\n--- AUTHOR MANAGEMENT ---");
            System.Console.WriteLine("1. Show All Authors");
            System.Console.WriteLine("2. Add New Author");
            System.Console.WriteLine("3. Update Author");
            System.Console.WriteLine("4. Remove Author");
            System.Console.WriteLine("0. Back to main menu");
            System.Console.Write("Select an option: ");

            string choice = System.Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    _showCommand.Execute();
                    break;
                case "2":
                    _addCommand.Execute();
                    break;
                case "3":
                    _updateCommand.Execute();
                    break;
                case "4":
                    _removeCommand.Execute();
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    System.Console.WriteLine("Invalid option, please try again.");
                    break;
            }
        }
    }
}