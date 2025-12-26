using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PublisherCommands
{
    public class AddPublisherCommand
    {
        private readonly PublisherDAO _publisherDao;
        private readonly AuthorDAO _authorDao;

        public AddPublisherCommand(PublisherDAO publisherDao, AuthorDAO authorDao)
        {
            _publisherDao = publisherDao;
            _authorDao = authorDao;
        }

        public void Execute()
        {
            System.Console.WriteLine("\n--- ADD NEW PUBLISHER ---");

            System.Console.Write("Publisher Name: ");
            string name = System.Console.ReadLine() ?? "";

            // Prikazujemo autore da bi korisnik mogao da izabere šefa i članove
            System.Console.WriteLine("\nAvailable Authors:");
            foreach (var author in _authorDao.GetAllAuthors())
            {
                System.Console.WriteLine($"{author.Id}: {author.FirstName} {author.LastName} (XP: {author.YearsOfExperience})");
            }

            System.Console.Write("\nEnter Head of Publisher ID (Must have 5+ years of XP): ");
            int hopId = int.Parse(System.Console.ReadLine() ?? "-1");
            Author? hop = _authorDao.GetAllAuthors().Find(a => a.Id == hopId);

            System.Console.Write("Enter IDs of Authors working for this publisher (separated by ';' e.g. 1;2): ");
            string authInput = System.Console.ReadLine() ?? "";
            List<int> authorIds = authInput.Split(';')
                                          .Where(s => !string.IsNullOrWhiteSpace(s))
                                          .Select(int.Parse)
                                          .ToList();
            Author selectedHop = _authorDao.getAuthorId(hopId);

            Publisher newPublisher = new Publisher(name, selectedHop, hopId);

            _publisherDao.AddPublisher(newPublisher);
            System.Console.WriteLine("Publisher successfully added!");
        }
    }
}

