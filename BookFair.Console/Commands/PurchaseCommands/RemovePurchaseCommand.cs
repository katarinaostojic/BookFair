using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PurchaseCommands
{
    public class RemovePurchaseCommand
    {
        private readonly PurchaseDAO _purchaseDao;

        public RemovePurchaseCommand(PurchaseDAO purchaseDao)
        {
            _purchaseDao = purchaseDao;
        }

        public void Execute()
        {
            System.Console.Write("Enter Purchase ID to remove: ");
            string input = System.Console.ReadLine() ?? "";

            int id;
            bool isNumber = int.TryParse(input, out id);

            if (isNumber)
            {
                Purchase? removed = _purchaseDao.DeletePurchase(id);

                if (removed != null)
                {
                    System.Console.WriteLine("Purchase successfully removed.");
                }
                else
                {
                    System.Console.WriteLine("Purchase with that ID not found.");
                }
            }
            else
            {
                System.Console.WriteLine("Invalid ID. Please enter a number.");
            }
        }
    }
}
