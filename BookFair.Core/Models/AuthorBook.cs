using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BookFair.Core.Serialization;

namespace BookFair.Core.Models;

public class AuthorBook : ISerializable
{
    public int AuthorId { get; set; }
    public int BookId { get; set; }

    public AuthorBook() { }

    public AuthorBook(int authorId, int bookId)
    {
        AuthorId = authorId;
        BookId = bookId;
    }

    public void FromCSV(string[] values)
    {
        AuthorId = int.Parse(values[0]);
        BookId = int.Parse(values[1]);
    }

    public string[] ToCSV()
    {
        return new string[] { AuthorId.ToString(), BookId.ToString() };
    }
}