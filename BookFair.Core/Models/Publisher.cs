using BookFair.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.Models
{
    public class Publisher : ISerializable
    {
        public int Id { get; set; }
        public string PublisherName { get; set; }
        public Author HeadOfPublisher { get; set; }
        public int AuthorId { get; set; }
        public List<Author> Authors { get; set; }
        //public List<Book> Books { get; set; }

        public Publisher()
        {
            Id = -1;
            PublisherName = string.Empty;
            HeadOfPublisher = new Author();
            Authors = new List<Author>();
            //Books = new List<Book>();
        }

        public Publisher(int id, string name, Author hop, int authorId)
        {
            Id = id;
            PublisherName = name;
            // Logical check: Author must have at least 5 years of experience
            if (hop != null && hop.YearsOfExperience >= 5)
            {
                HeadOfPublisher = hop;
            }
            else
            {
                HeadOfPublisher = null;
            }
            AuthorId = authorId;
            Authors = new List<Author>();
            //Books = new List<Book>();
        }

        public Publisher(string name, Author hop, int authorId)
        {
            Id = -1;
            PublisherName = name;
            if (hop != null && hop.YearsOfExperience >= 5)
            {
                HeadOfPublisher = hop;
            }
            else
            {
                HeadOfPublisher = null;
            }
            AuthorId = authorId;
            Authors = new List<Author>();
            //Books = new List<Book>();
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                PublisherName,
                AuthorId != null ? AuthorId.ToString() : "-1"
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            PublisherName = values[1];
            AuthorId = int.Parse(values[2]);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Id: {Id}\n");
            sb.AppendLine($"Name: {PublisherName}\n");
            sb.AppendLine($"Head of Publisher: {(HeadOfPublisher != null ? HeadOfPublisher.FirstName + " " + HeadOfPublisher.LastName : "None")}");

            sb.AppendLine("Authors: ");
            if (Authors != null && Authors.Count > 0)
            {
                sb.AppendLine(string.Join(", ", Authors.Select(a => a.FirstName + " " + a.LastName)));
            }
            else
            {
                sb.AppendLine("No authors listed.");
            }

            /*sb.AppendLine("Books: ");
            if (Books != null && Books.Count > 0)
            {
                sb.AppendLine(string.Join(", ", Books.Select(b => b.Title)));
            }
            else
            {
                sb.AppendLine("No books listed.");
            } */

            return sb.ToString();
        }
    }
}
