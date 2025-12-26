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
        private readonly BookDAO _bookDao;

        public UpdatePublisherCommand(PublisherDAO publisherDao, AuthorDAO authorDao, BookDAO bookDao)
        {
            _publisherDao = publisherDao;
            _authorDao = authorDao;
            _bookDao = bookDao;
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
            //Author? hop = _authorDao.GetAllAuthors().Find(a => a.Id == hopId);

            //Author? hop = _authorDao.getAuthorId(hopId);

            Author? selectedHop = _authorDao.getAuthorId(hopId);

            // Ako je korisnik uneo novog šefa, proveravamo uslov od 5 godina
            if (selectedHop == null || selectedHop.YearsOfExperience < 5)
            {
                System.Console.WriteLine("Error! Author not found or doesn't have 5+ years of experience. Keeping old Head of Publisher.");
                hopId = oldPub.AuthorId;
            }

            // 3. AŽURIRANJE KNJIGA (Po uzoru na autore u UpdateBookCommand)
            System.Console.Write("Do you want to update books for this publisher? (y/n): ");
            if (System.Console.ReadLine()?.ToLower() == "y")
            {
                // Prvo "oslobađamo" stare knjige ovog izdavača
                foreach (var book in _bookDao.GetAllBooks().Where(b => b.PublisherId == id))
                {
                    book.PublisherId = -1;
                    _bookDao.UpdateBook(book);
                }

                System.Console.WriteLine("\nAvailable Books (that don't have a publisher):");
                _bookDao.GetAllBooks()
                    .Where(b => b.PublisherId <= 0)
                    .ToList()
                    .ForEach(b => System.Console.WriteLine($"{b.Id}: {b.Title}"));

                while (true)
                {
                    System.Console.Write("Enter Book ID to add to this publisher (or '0' to finish): ");
                    if (int.TryParse(System.Console.ReadLine(), out int bookId))
                    {
                        if (bookId == 0) break;

                        Book? book = _bookDao.GetBookId(bookId);
                        if (book != null)
                        {
                            book.PublisherId = id;
                            _bookDao.UpdateBook(book);
                            System.Console.WriteLine($"Book '{book.Title}' added.");
                        }
                        else System.Console.WriteLine("Book not found.");
                    }
                }
            }

            _publisherDao.EditPublisher(id, name, hopId);

            _publisherDao.SetBookDAO(_bookDao);

            System.Console.WriteLine("Publisher updated!");
        }
    }
}
