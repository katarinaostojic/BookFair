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

    //imamo vezu vise - vise (M : N)
    //1|978-86|Na Drini ćuprija|Roman|1945|1200|400|1;2;5|10
    //ako ima vise autora oni ce biti razdvojeni ;
    public List<int> AuthorIds { get; set; }
    public List<Author> Authors { get; set; }

    //public Publisher Publisher { get; set; }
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
        AuthorIds = new List<int>();
        Authors = new List<Author>();
        PublisherId = -1;
        BuyerIds = new List<int>();
        WishlistVisitorIds = new List<int>();
    }

    public Book(int id, string isbn, string title, string genre, int releaseYear, double price, int pageCount, List<int> authorIds, int publisherId)
    {
        Id = id;
        ISBN = isbn;
        Title = title;
        Genre = genre;
        ReleaseYear = releaseYear;
        Price = price;
        PageCount = pageCount;
        AuthorIds = authorIds;
        Authors = new List<Author>();
        PublisherId = publisherId;
        BuyerIds = new List<int>();
        WishlistVisitorIds = new List<int>();
    }

    public Book(string isbn, string title, string genre, int releaseYear, double price, int pageCount, List<int> authorIds, int publisherId)
    {
        Id = -1;
        ISBN = isbn;
        Title = title;
        Genre = genre;
        ReleaseYear = releaseYear;
        Price = price;
        PageCount = pageCount;
        AuthorIds = authorIds;
        Authors = new List<Author>();
        PublisherId = publisherId;
        BuyerIds = new List<int>();
        WishlistVisitorIds = new List<int>();
    }

    public string[] ToCSV()
    {
        // Ovo je za listu autoraIdeva odvojeno ; - "1;2;3"
        string authorIdsCsv = string.Join(";", AuthorIds);

        string[] csvValues =  { Id.ToString(),
                                ISBN,
                                Title,
                                Genre,
                                ReleaseYear.ToString(),
                                Price.ToString(),
                                PageCount.ToString(),
                                authorIdsCsv,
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

        // "1;2;3" u List<int>
        if (!string.IsNullOrEmpty(values[7]))
        {
            AuthorIds = values[7].Split(';')
                                 .Select(int.Parse)
                                 .ToList();
        }
        else
        {
            AuthorIds = new List<int>();
        }

        PublisherId = int.Parse(values[8]);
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
        sb.Append($"Publisher Id: {PublisherId} \n");
        sb.Append("Authors: ");

        if (Authors != null && Authors.Count > 0)
        {
            //za ime i prezime autora
            sb.Append(string.Join(", ", Authors.Select(a => $"{a.FirstName} {a.LastName}")));
        }
        else
        {
            sb.Append($"Ids ({string.Join(";", AuthorIds)})");
        }

        sb.Append($"Number of Buyers: {BuyerIds.Count} \n");
        sb.Append($"On Wishlists: {WishlistVisitorIds.Count} \n");

        return sb.ToString();
    }
}
