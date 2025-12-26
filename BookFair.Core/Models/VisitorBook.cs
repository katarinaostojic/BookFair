using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookFair.Core.Serialization;

namespace BookFair.Core.Models
{
    public class VisitorBook : ISerializable
    {
        public int VisitorId { get; set; }
        public int BookId { get; set; }

        public VisitorBook() { }

        public VisitorBook(int visitorId, int bookId)
        {
            VisitorId = visitorId;
            BookId = bookId;
        }

        public void FromCSV(string[] values)
        {
            VisitorId = int.Parse(values[0]);
            BookId = int.Parse(values[1]);
        }

        public string[] ToCSV()
        {
            return new string[] { VisitorId.ToString(), BookId.ToString() };
        }
    }
}
