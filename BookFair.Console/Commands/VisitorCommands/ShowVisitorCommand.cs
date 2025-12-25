using BookFair.Core.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.VisitorCommands
{
    public class ShowVisitorCommand
    {
        private readonly VisitorDAO _visitorDAO;

        public ShowVisitorCommand(VisitorDAO visitorDAO)
        {
            _visitorDAO = visitorDAO;
        }

        public void Execute()
        {
            var visitors = _visitorDAO.getAllVisitors();
            if (visitors.Count == 0)
            {
                System.Console.WriteLine("No visitors found in the system.");
                return;
            }

            System.Console.WriteLine("\n--- VISITOR LIST ---");
            foreach (var visitor in visitors)
            {
                System.Console.WriteLine(visitor.ToString());
                System.Console.WriteLine("-----------------------");
            }
        }
    }
}
