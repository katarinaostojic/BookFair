using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.VisitorCommands
{
    public class RemoveVisitorCommand
    {
        private readonly VisitorDAO _visitorDao;

        public RemoveVisitorCommand(VisitorDAO visitorDao)
        {
            _visitorDao = visitorDao;
        }

        public void Execute()
        {
            System.Console.Write("Enter Visitor ID to remove: ");
            string input = System.Console.ReadLine() ?? "";

            int id;
            bool isNumber = int.TryParse(input, out id);

            if (isNumber)
            {
                Visitor? removedVisitor = _visitorDao.DeleteVisitor(id);

                if (removedVisitor != null)
                {
                    System.Console.WriteLine("Visitor successfully removed.");
                }
                else
                {
                    System.Console.WriteLine("Visitor with that ID not found.");
                }
            }
            else
            {
                System.Console.WriteLine("Invalid ID. Please enter a number.");
            }
        }
    }
}
