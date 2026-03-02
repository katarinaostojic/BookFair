using BookFair.Core.DAO;
using BookFair.Console.Commands.PublisherCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Controllers
{
    internal class PublisherCController
    {
        private readonly PublisherDAO _publisherDao;
        private readonly AuthorDAO _authorDao;
        private readonly BookDAO _bookDao;

        private readonly AddPublisherCommand _addCommand;
        private readonly ShowPublisherCommand _showCommand;
        private readonly RemovePublisherCommand _removeCommand;
        private readonly UpdatePublisherCommand _updateCommand;

        public PublisherCController(PublisherDAO publisherDao, AuthorDAO authorDao, BookDAO bookDao)
        {
            _publisherDao = publisherDao;
            _authorDao = authorDao;
            _bookDao = bookDao;

            _addCommand = new AddPublisherCommand(_publisherDao, _authorDao, _bookDao);
            _showCommand = new ShowPublisherCommand(_publisherDao);
            _removeCommand = new RemovePublisherCommand(_publisherDao);
            _updateCommand = new UpdatePublisherCommand(_publisherDao, _authorDao, _bookDao);
        }

        public void RunMenu()
        {
            bool exit = false;
            while (!exit)
            {
                System.Console.WriteLine("\n--- PUBLISHER MANAGEMENT ---");
                System.Console.WriteLine("1. Show All Publishers");
                System.Console.WriteLine("2. Add New Publisher");
                System.Console.WriteLine("3. Update Publisher");
                System.Console.WriteLine("4. Remove Publisher");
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
}
