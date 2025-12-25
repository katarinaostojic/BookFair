using BookFair.Core.DAO;
using BookFair.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Console.Commands.PublisherCommands
{
    internal class UpdatePublisherCommand
    {
        private readonly PublisherDAO _publisherDao;
        private readonly AuthorDAO _authorDao;

        public UpdatePublisherCommand(PublisherDAO publisherDao, AuthorDAO authorDao)
        {
            _publisherDao = publisherDao;
            _authorDao = authorDao;
        }

        public void Execute()
        {
            System.Console.Write("Enter Publisher ID to update: ");
            if (!int.TryParse(System.Console.ReadLine(), out int id)) return;

            Publisher? oldPub = _publisherDao.GetPublisherId(id);
            if (oldPub == null) { System.Console.WriteLine("Publisher not found."); return; }

            System.Console.WriteLine("Press Enter to keep old value.");

            System.Console.Write($"New Name [{oldPub.PublisherName}]: ");
            string name = System.Console.ReadLine() ?? "";
            if (string.IsNullOrEmpty(name)) name = oldPub.PublisherName;

            System.Console.Write($"New Head of Publisher ID [{oldPub.AuthorId}]: ");
            string hopIn = System.Console.ReadLine() ?? "";
            int hopId = string.IsNullOrEmpty(hopIn) ? oldPub.AuthorId : int.Parse(hopIn);
            Author? hop = _authorDao.GetAllAuthors().Find(a => a.Id == hopId);

            System.Console.Write($"New Author IDs [{string.Join(";", oldPub.AuthorIds)}]: ");
            string authIn = System.Console.ReadLine() ?? "";
            List<int> authorIds = string.IsNullOrEmpty(authIn) ? oldPub.AuthorIds :
                                 authIn.Split(';').Where(s => !string.IsNullOrWhiteSpace(s)).Select(int.Parse).ToList();


            _publisherDao.EditPublisher(id, name, hop, hopId, authorIds);

            System.Console.WriteLine("Publisher updated!");
        }
    }
}
