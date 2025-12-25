using BookFair.Core.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PurchaseCommands
{
    public class ShowPurchaseCommand
    {
        private readonly PurchaseDAO _purchaseDAO;

        public ShowPurchaseCommand(PurchaseDAO purchaseDAO)
        {
            _purchaseDAO = purchaseDAO;
        }

        public void Execute()
        {
            var purchases = _purchaseDAO.getAllPurchases();
            if (purchases.Count == 0)
            {
                System.Console.WriteLine("No purchases found in the system.");
                return;
            }

            System.Console.WriteLine("\n--- PURCHASE LIST ---");
            foreach (var p in purchases)
            {
                System.Console.WriteLine(p.ToString());
                System.Console.WriteLine("-----------------------");
            }
        }
    }
}
