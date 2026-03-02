using BookFair.Core.DAO;
using BookFair.Console.Commands.VisitorCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Controllers
{
    public class VisitorCController
    {
        private readonly VisitorDAO _visitorDao;
        private readonly AddressDAO _addressDao;
        private readonly VisitorBookDAO _visitorBookDao;
        private readonly BookDAO _bookDao;

        private readonly AddVisitorCommand _addCommand;
        private readonly ShowVisitorCommand _showCommand;
        private readonly RemoveVisitorCommand _removeCommand;
        private readonly UpdateVisitorCommand _updateCommand;

        public VisitorCController(VisitorDAO visitorDao, AddressDAO addressDao, VisitorBookDAO visitorBookDao, BookDAO bookDao)
        {
            _visitorDao = visitorDao;
            _addressDao = addressDao;
            _visitorBookDao = visitorBookDao;
            _bookDao = bookDao;

            _addCommand = new AddVisitorCommand(_visitorDao, _addressDao);
            _showCommand = new ShowVisitorCommand(_visitorDao, _bookDao, _visitorBookDao);
            _removeCommand = new RemoveVisitorCommand(_visitorDao, visitorBookDao);
            _updateCommand = new UpdateVisitorCommand(_visitorDao, _addressDao);
        }

        public void RunMenu()
        {
            bool exit = false;
            while (!exit)
            {
                System.Console.WriteLine("\n--- VISITOR MANAGEMENT ---");
                System.Console.WriteLine("1. Show All Visitors");
                System.Console.WriteLine("2. Add New Visitor");
                System.Console.WriteLine("3. Update Visitor");
                System.Console.WriteLine("4. Remove Visitor");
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
