using BookFair.Core.Models;
using System.Linq;

namespace BookFair.WPF.DTO
{
    public class WishlistBookRowDTO
    {
        public int BookId { get; }

        public string ISBN { get; }
        public string Naziv { get; }
        public string Autor { get; }
        public string Izdavac { get; }
        public double Cena { get; }

        public WishlistBookRowDTO(Book book)
        {
            BookId = book.Id;
            ISBN = book.ISBN;
            Naziv = book.Title;
            Autor = (book.Authors == null || book.Authors.Count == 0)
                ? string.Empty
                : string.Join(", ", book.Authors.Select(a => $"{a.FirstName} {a.LastName}"));
            Izdavac = book.Publisher?.PublisherName ?? string.Empty;
            Cena = book.Price;
        }
    }
}