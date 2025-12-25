using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PublisherCommands
{
    public class RemovePublisherCommand
    {
        private readonly PublisherDAO _publisherDao;

        public RemovePublisherCommand(PublisherDAO publisherDao)
        {
            _publisherDao = publisherDao;
        }

        public void Execute()
        {
            System.Console.Write("Enter Publisher ID to remove: ");
            string input = System.Console.ReadLine() ?? "";

            if (int.TryParse(input, out int id))
            {
                Publisher? removed = _publisherDao.DeletePublisher(id);
                if (removed != null)
                    System.Console.WriteLine("Publisher successfully removed.");
                else
                    System.Console.WriteLine("Publisher not found.");
            }
            else
            {
                System.Console.WriteLine("Invalid ID format.");
            }
        }
    }
}
