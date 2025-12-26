using System;
using System.Collections.Generic;
using System.Linq;
using BookFair.Core.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.Models;
public class Book : ISerializable
{
   public int Id { get; set; } 
    public string ISBN { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int ReleaseYear { get; set; }
    public double Price { get; set; }
    public int PageCount { get; set; }

    //imamo vezu vise - vise (M : N) za autora i knjigu
    //puni se preko AuthorsBook
    public List<Author> Authors { get; set; }

    public Publisher Publisher { get; set; }
    public int PublisherId { get; set; }

    public List<int> BuyerIds { get; set; }
    public List<int> WishlistVisitorIds { get; set; }

    public Book()
    {
        Id = -1;
        ISBN = string.Empty;
        Title = string.Empty;
        Genre = string.Empty;
        ReleaseYear = 0;
        Price = 0.0;
        PageCount = 0;
        Authors = new List<Author>();
        PublisherId = -1;
        BuyerIds = new List<int>();
        WishlistVisitorIds = new List<int>();
    }

    public Book(int id, string isbn, string title, string genre, int releaseYear, double price, int pageCount, int publisherId)
    {
        Id = id;
        ISBN = isbn;
        Title = title;
        Genre = genre;
        ReleaseYear = releaseYear;
        Price = price;
        PageCount = pageCount;
        Authors = new List<Author>();
        PublisherId = publisherId;
        BuyerIds = new List<int>();
        WishlistVisitorIds = new List<int>();
    }

    public Book(string isbn, string title, string genre, int releaseYear, double price, int pageCount, int publisherId)
    {
        Id = -1;
        ISBN = isbn;
        Title = title;
        Genre = genre;
        ReleaseYear = releaseYear;
        Price = price;
        PageCount = pageCount;
        Authors = new List<Author>();
        PublisherId = publisherId;
        BuyerIds = new List<int>();
        WishlistVisitorIds = new List<int>();
    }

    public string[] ToCSV()
    {

        string[] csvValues =  { Id.ToString(),
                                ISBN,
                                Title,
                                Genre,
                                ReleaseYear.ToString(),
                                Price.ToString(),
                                PageCount.ToString(),
                                PublisherId.ToString()};

        return csvValues;
    }

    public void FromCSV(string[] values)
    {
        Id = int.Parse(values[0]);
        ISBN = values[1];
        Title = values[2];
        Genre = values[3];
        ReleaseYear = int.Parse(values[4]);
        Price = double.Parse(values[5]);
        PageCount = int.Parse(values[6]);
        PublisherId = int.Parse(values[7]);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append($"Id: {Id} \n");
        sb.Append($"ISBN: {ISBN} \n");
        sb.Append($"Title: {Title} \n");
        sb.Append($"Genre: {Genre} \n");
        sb.Append($"Release Year: {ReleaseYear} \n");
        sb.Append($"Price: {Price} RSD \n");
        sb.Append($"Page Count: {PageCount} \n");

        if (Publisher != null)
        {
            sb.Append($"Publisher: {Publisher.PublisherName} \n"); // Pretpostavljam da Publisher ima polje Name
        }
        else
        {
            sb.Append("Publisher: Not assigned \n");
        }

        sb.Append("Authors: ");

        if (Authors != null && Authors.Count > 0)
        {
            //za ime i prezime autora
            sb.Append(string.Join(", ", Authors.Select(a => $"{a.FirstName} {a.LastName}")));
        }
        else
        {
            sb.Append($"No authors assigned.");
        }

        sb.Append($"\nNumber of Buyers: {BuyerIds.Count} \n");
        sb.Append($"On Wishlists: {WishlistVisitorIds.Count} \n");

        return sb.ToString();
    }
}
