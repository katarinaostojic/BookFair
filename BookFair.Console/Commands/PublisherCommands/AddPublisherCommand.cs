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

            // 1. IZBOR ŠEFA (Head of Publisher) SA PROVEROM ISKUSTVA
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
                        break; // Uslov ispunjen
                    }
                    System.Console.WriteLine("Error! Author not found or doesn't have 5+ years of experience.");
                }
            }

            // 2. KREIRANJE IZDAVAČA
            // Prvo ga dodajemo u bazu da dobije ID, pre nego što mu dodelimo knjige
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
                        _bookDao.UpdateBook(book); // Čuvamo promenu u books.csv
                        System.Console.WriteLine($"Book '{book.Title}' added to {newPublisher.PublisherName}.");
                    }
                    else
                    {
                        System.Console.WriteLine("Book not found. Try again.");
                    }
                }
            }

            // 4. SINHRONIZACIJA
            // Pozivamo SetBookDAO ponovo ili BindData da bi izdavač povukao listu knjiga i autore
            _publisherDao.SetBookDAO(_bookDao);

            System.Console.WriteLine("\nPublisher, books, and authors successfully linked!");

            /* Prikazujemo autore da bi korisnik mogao da izabere šefa i članove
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
            System.Console.WriteLine("Publisher successfully added!");*/
        }
    }
}

