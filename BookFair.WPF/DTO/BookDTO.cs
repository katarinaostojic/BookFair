using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BookFair.Core.Models;

namespace BookFair.WPF.DTO
{
    public class BookDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string isbn;
        public string ISBN
        {
            get => isbn;
            set { if (value != isbn) { isbn = value; OnPropertyChanged(); } }
        }

        private string title;
        public string Title
        {
            get => title;
            set { if (value != title) { title = value; OnPropertyChanged(); } }
        }

        private string genre;
        public string Genre
        {
            get => genre;
            set { if (value != genre) { genre = value; OnPropertyChanged(); } }
        }

        private string releaseYear;
        public string ReleaseYear
        {
            get => releaseYear;
            set { if (value != releaseYear) { releaseYear = value; OnPropertyChanged(); } }
        }

        private string price;
        public string Price
        {
            get => price;
            set { if (value != price) { price = value; OnPropertyChanged(); } }
        }

        private string pageCount;
        public string PageCount
        {
            get => pageCount;
            set { if (value != pageCount) { pageCount = value; OnPropertyChanged(); } }
        }

        private int? publisherId;
        public int? PublisherId
        {
            get => publisherId;
            set { if (value != publisherId) { publisherId = value; OnPropertyChanged(); } }
        }

        private readonly Regex _isbnRegex = new Regex(@"^[0-9]{10}([0-9]{3})?$|^[0-9\-]{10,20}$");

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(ISBN))
                {
                    if (string.IsNullOrWhiteSpace(ISBN)) return "ISBN je obavezan!";
                    if (!_isbnRegex.IsMatch(ISBN)) return "ISBN nije u ispravnom formatu!";
                }
                else if (columnName == nameof(Title))
                {
                    if (string.IsNullOrWhiteSpace(Title)) return "Naziv je obavezan!";
                }
                else if (columnName == nameof(Genre))
                {
                    if (string.IsNullOrWhiteSpace(Genre)) return "Zanr je obavezan!";
                }
                else if (columnName == nameof(ReleaseYear))
                {
                    if (string.IsNullOrWhiteSpace(ReleaseYear)) return "Godina izdanja je obavezna!";
                    if (!int.TryParse(ReleaseYear, out int y)) return "Godina izdanja mora biti broj!";
                    if (y <= 0 || y > DateTime.Today.Year) return "Godina izdanja nije validna!";
                }
                else if (columnName == nameof(Price))
                {
                    if (string.IsNullOrWhiteSpace(Price)) return "Cena je obavezna!";
                    if (!double.TryParse(Price, out double p)) return "Cena mora biti broj!";
                    if (p < 0) return "Cena mora biti pozitivan broj!";
                }
                else if (columnName == nameof(PageCount))
                {
                    if (string.IsNullOrWhiteSpace(PageCount)) return "Broj strana je obavezan!";
                    if (!int.TryParse(PageCount, out int pc)) return "Broj strana mora biti broj!";
                    if (pc <= 0) return "Broj strana mora biti veci od 0!";
                }
                else if (columnName == nameof(PublisherId))
                {
                    if (PublisherId == null) return "Morate izabrati izdavaca!";
                }

                return null;
            }
        }

        private readonly string[] _validatedProperties =
        {
            nameof(ISBN), nameof(Title), nameof(Genre),
            nameof(ReleaseYear), nameof(Price), nameof(PageCount),
            nameof(PublisherId)
        };

        public bool IsValid
        {
            get
            {
                foreach (var prop in _validatedProperties)
                    if (this[prop] != null) return false;
                return true;
            }
        }

        public Book ToBook()
        {
            return new Book(
                Id,
                ISBN,
                Title,
                Genre,
                int.Parse(ReleaseYear),
                double.Parse(Price),
                int.Parse(PageCount),
                PublisherId!.Value
            );
        }

        public BookDTO() { }

        // za edit
        public BookDTO(Book b)
        {
            Id = b.Id;
            ISBN = b.ISBN;
            Title = b.Title;
            Genre = b.Genre;
            ReleaseYear = b.ReleaseYear.ToString();
            Price = b.Price.ToString();
            PageCount = b.PageCount.ToString();
            PublisherId = b.PublisherId;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
        }
    }
}
