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
        public DateTime PurchaseDate { get; set; }
        public int Rating { get; set; } // 1-5
        public string Comment { get; set; }

        public Purchase()
        {
            Id = -1;
            Buyer = new Visitor();
            PurchasedBook = new Book();
            PurchaseDate = DateTime.MinValue;
            Rating = 0;
            Comment = string.Empty;
        }

        public Purchase(int id, Visitor buyer, int visitorId, Book purchasedBook, int bookId,
                        DateTime purchaseDate, int rating, string comment)
        {
            Id = id;
            Buyer = buyer;
            VisitorId = visitorId;
            PurchasedBook = purchasedBook;
            BookId = bookId;
            PurchaseDate = purchaseDate;
            Rating = rating;
            Comment = comment;
        }



        public Purchase(Visitor buyer, int visitorId, Book purchasedBook, int bookId,
                        DateTime purchaseDate, int rating, string comment)
        {
            Id = -1;
            Buyer = buyer;
            VisitorId = visitorId;
            PurchasedBook = purchasedBook;
            BookId = bookId;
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
            PurchaseDate = DateTime.Parse(values[3]);
            Rating = int.Parse(values[4]);
            Comment = values[5];
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"Purchase ID: {Id}\n");
            sb.AppendLine($"Visitor: {Buyer?.FirstName} {Buyer?.LastName} (ID: {VisitorId})\n");
            sb.AppendLine($"Book: {PurchasedBook?.Title} (ID: {BookId})\n");
            sb.AppendLine($"Date: {PurchaseDate:yyyy-MM-dd}\n");
            sb.AppendLine($"Rating: {Rating}/5\n");
            sb.AppendLine($"Comment: {Comment}\n");

            return sb.ToString();
        }
    }
}
