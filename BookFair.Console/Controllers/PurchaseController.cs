using BookFair.Core.DAO;
using BookFair.Console.Commands.PurchaseCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Controllers
{
    public class PurchaseController
    {
        private readonly PurchaseDAO _purchaseDao;
        private readonly VisitorDAO _visitorDao;
        private readonly BookDAO _bookDao;

        private readonly AddPurchaseCommand _addCommand;
        private readonly ShowPurchaseCommand _showCommand;
        private readonly RemovePurchaseCommand _removeCommand;
        private readonly UpdatePurchaseCommand _updateCommand;

        public PurchaseController(PurchaseDAO purchaseDao, VisitorDAO visitorDao, BookDAO bookDao)
        {
            _purchaseDao = purchaseDao;
            _visitorDao = visitorDao;
            _bookDao = bookDao;

            _addCommand = new AddPurchaseCommand(_purchaseDao, _visitorDao, _bookDao);
            _showCommand = new ShowPurchaseCommand(_purchaseDao);
            _removeCommand = new RemovePurchaseCommand(_purchaseDao);
            _updateCommand = new UpdatePurchaseCommand(_purchaseDao, _visitorDao, _bookDao);
        }

        public void RunMenu()
        {
            bool exit = false;
            while (!exit)
            {
                System.Console.WriteLine("\n--- PURCHASE MANAGEMENT ---");
                System.Console.WriteLine("1. Show All Purchases");
                System.Console.WriteLine("2. Add New Purchase");
                System.Console.WriteLine("3. Update Purchase");
                System.Console.WriteLine("4. Remove Purchase");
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
