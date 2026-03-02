using BookFair.Core.DAO;
using BookFair.Console.Commands.BookCommands;

namespace BookFair.Console.Controllers;

public class BookCController
{
    private readonly BookDAO _bookDao;
    private readonly AuthorDAO _authorDao;
    private readonly AuthorBookDAO _authorBookDao;
    private readonly PublisherDAO _publisherDao; // Dodato

    private readonly ShowBooksCommand _showCommand;
    private readonly AddBookCommand _addCommand;
    private readonly UpdateBookCommand _updateCommand;
    private readonly RemoveBookCommand _removeCommand;

    // Dodat PublisherDAO u konstruktor
    public BookCController(BookDAO bookDao, AuthorDAO authorDao, AuthorBookDAO authorBookDao, PublisherDAO publisherDao)
    {
        _bookDao = bookDao;
        _authorDao = authorDao;
        _authorBookDao = authorBookDao;
        _publisherDao = publisherDao; // Inicijalizacija

        _showCommand = new ShowBooksCommand(_bookDao);

        // Ovde prosleđujemo _publisherDao komandama
        _addCommand = new AddBookCommand(_bookDao, _authorDao, _authorBookDao, _publisherDao);
        _updateCommand = new UpdateBookCommand(_bookDao, _authorDao, _authorBookDao, _publisherDao);

        _removeCommand = new RemoveBookCommand(_bookDao, _authorBookDao);
    }

    public void RunMenu()
    {
        bool exit = false;
        while (!exit)
        {
            System.Console.WriteLine("\n--- BOOK MANAGEMENT ---");
            System.Console.WriteLine("1. Show All Books");
            System.Console.WriteLine("2. Add New Book");
            System.Console.WriteLine("3. Update Book");
            System.Console.WriteLine("4. Remove Book");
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
                    System.Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
}