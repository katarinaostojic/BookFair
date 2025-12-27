using BookFair.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace BookFair.Core.Models
{
    public class Purchase : ISerializable
    {
        public int Id { get; set; }
        public Visitor Buyer { get; set; }
        public int VisitorId { get; set; }
        public Book PurchasedBook { get; set; }
        public int BookId { get; set; }
        public DateOnly PurchaseDate { get; set; }
        public int Rating { get; set; } // 1-5
        public string Comment { get; set; }

        public Purchase()
        {
            Id = -1;
            Buyer = null;
            PurchasedBook = null;
            PurchaseDate = DateOnly.MinValue;
            Rating = 0;
            Comment = string.Empty;
        }

        public Purchase(int id, int visitorId, int bookId,
                        DateOnly purchaseDate, int rating, string comment)
        {
            Id = id;
            Buyer = null;
            VisitorId = visitorId;
            PurchasedBook = null;
            BookId = bookId;
            PurchaseDate = purchaseDate;
            Rating = rating;
            Comment = comment;
        }



        public Purchase(int visitorId, int bookId,
                        DateOnly purchaseDate, int rating, string comment)
        {
            Id = -1;
            Buyer = null;
            VisitorId = visitorId;
            PurchasedBook = null;
            BookId = bookId;
            PurchaseDate = purchaseDate;
            Rating = rating;
            Comment = comment;
        }

        public Purchase(Visitor buyer, Book purchasedBook,
                        DateOnly purchaseDate, int rating, string comment)
        {
            Id = -1;
            Buyer = buyer;
            VisitorId = buyer.Id;
            PurchasedBook = purchasedBook;
            BookId = purchasedBook.Id;
            PurchaseDate = purchaseDate;
            Rating = rating;
            Comment = comment;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                VisitorId.ToString(),
                BookId.ToString(),
                PurchaseDate.ToString("yyyy-MM-dd"),
                Rating.ToString(),
                Comment
            };
            return csvValues;
        }



        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            VisitorId = int.Parse(values[1]);
            BookId = int.Parse(values[2]);
            PurchaseDate = DateOnly.Parse(values[3]);
            Rating = int.Parse(values[4]);
            Comment = values[5];
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Purchase ID: {Id}\n");
            if (Buyer != null)
            {
                sb.Append($"Adresa: {Buyer.FirstName} {Buyer.LastName} \n");
            }
            else
            {
                sb.Append($"Buyer cannot be found \n");
            }
            if (PurchasedBook != null)
            {
                sb.Append($"Book: {PurchasedBook.Title} \n");
            }
            else
            {
                sb.Append($"Book cannot be found \n");
            }
            sb.AppendLine($"Date: {PurchaseDate:yyyy-MM-dd}\n");
            sb.AppendLine($"Rating: {Rating}/5\n");
            sb.AppendLine($"Comment: {Comment}\n");

            return sb.ToString();
        }
    }
}
