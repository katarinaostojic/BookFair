using BookFair.Core.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PublisherCommands
{
    public class ShowPublisherCommand
    {
        private readonly PublisherDAO _publisherDao;

        public ShowPublisherCommand(PublisherDAO publisherDao)
        {
            _publisherDao = publisherDao;
        }

        public void Execute()
        {
            var publishers = _publisherDao.GetAllPublishers();
            if (publishers.Count == 0)
            {
                System.Console.WriteLine("No publishers found in the database.");
                return;
            }

            System.Console.WriteLine("\n--- PUBLISHER LIST ---");
            foreach (var pub in publishers)
            {
                System.Console.WriteLine(pub.ToString());
                System.Console.WriteLine("-----------------------");
            }
        }
    }
}
