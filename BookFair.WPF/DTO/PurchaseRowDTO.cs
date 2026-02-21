using BookFair.Core.Models;

namespace BookFair.WPF.DTO
{
    public class PurchaseRowDTO
    {
        public int PurchaseId { get; }
        public int BookId { get; }
        public string ISBN { get; }
        public string Naziv { get; }
        public string Datum { get; }
        public int Ocena { get; }
        public double Cena { get; }

        public PurchaseRowDTO(Purchase p)
        {
            PurchaseId = p.Id;
            BookId = p.BookId;

            ISBN = p.PurchasedBook?.ISBN ?? string.Empty;
            Naziv = p.PurchasedBook?.Title ?? string.Empty;
            Datum = p.PurchaseDate.ToString("dd.MM.yyyy.");
            Ocena = p.Rating;
            Cena = p.PurchasedBook?.Price ?? 0;
        }
    }
}