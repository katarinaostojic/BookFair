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
        private readonly BookDAO _bookDao;

        public AddPublisherCommand(PublisherDAO publisherDao, AuthorDAO authorDao, BookDAO bookDao)
        {
            _publisherDao = publisherDao;
            _authorDao = authorDao;
            _bookDao = bookDao;
        }

        public void Execute()
        {
            System.Console.WriteLine("\n--- ADD NEW PUBLISHER ---");

            System.Console.Write("Publisher Name: ");
            string name = System.Console.ReadLine() ?? "";


            System.Console.WriteLine("\nAvailable Authors for Head of Publisher (Min 5 years XP):");
            _authorDao.GetAllAuthors()
                .Where(a => a.YearsOfExperience >= 5)
                .ToList()
                .ForEach(a => System.Console.WriteLine($"{a.Id}: {a.FirstName} {a.LastName} ({a.YearsOfExperience} years XP)"));

            int hopId;
            Author? selectedHop = null;

            while (true)
            {
                System.Console.Write("\nEnter Head of Publisher ID: ");
                if (int.TryParse(System.Console.ReadLine(), out hopId))
                {
                    selectedHop = _authorDao.getAuthorId(hopId);
                    if (selectedHop != null && selectedHop.YearsOfExperience >= 5)
                    {
                        break; 
                    }
                    System.Console.WriteLine("Error! Author not found or doesn't have 5+ years of experience.");
                }
            }



            Publisher newPublisher = new Publisher(name, selectedHop, hopId);
            _publisherDao.AddPublisher(newPublisher);

            System.Console.WriteLine("\nAvailable Books (that don't have a publisher yet):");
            _bookDao.GetAllBooks()
                .Where(b => b.PublisherId <= 0) // Prikazujemo samo slobodne knjige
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
                        // Menjamo PublisherId u knjizi
                        book.PublisherId = newPublisher.Id;
                        _bookDao.UpdateBook(book); 
                        System.Console.WriteLine($"Book '{book.Title}' added to {newPublisher.PublisherName}.");
                    }
                    else
                    {
                        System.Console.WriteLine("Book not found. Try again.");
                    }
                }
            }


            _publisherDao.SetBookDAO(_bookDao);

            System.Console.WriteLine("\nPublisher, books, and authors successfully linked!");

        }
    }
}

