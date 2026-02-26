using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using BookFair.Core.Models;
using BookFair.WPF.Localization;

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

        // UNIQUE hook (WPF side sets this)
        public Func<int, string, bool>? IsbnExists { get; set; }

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

        private string T(string key) => TranslationSource.Instance[key];

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(ISBN))
                {
                    if (string.IsNullOrWhiteSpace(ISBN)) return T("Val_Book_ISBN_Required");
                    if (!_isbnRegex.IsMatch(ISBN)) return T("Val_Book_ISBN_Format");

                    // UNIQUE
                    if (IsbnExists != null && IsbnExists(Id, ISBN))
                        return T("Err_Unique_ISBN");
                }
                else if (columnName == nameof(Title))
                {
                    if (string.IsNullOrWhiteSpace(Title)) return T("Val_Book_Title_Required");
                }
                else if (columnName == nameof(Genre))
                {
                    if (string.IsNullOrWhiteSpace(Genre)) return T("Val_Book_Genre_Required");
                }
                else if (columnName == nameof(ReleaseYear))
                {
                    if (string.IsNullOrWhiteSpace(ReleaseYear)) return T("Val_Book_ReleaseYear_Required");
                    if (!int.TryParse(ReleaseYear, out int y)) return T("Val_Book_ReleaseYear_Number");
                    if (y <= 0 || y > DateTime.Today.Year) return T("Val_Book_ReleaseYear_Range");
                }
                else if (columnName == nameof(Price))
                {
                    if (string.IsNullOrWhiteSpace(Price)) return T("Val_Book_Price_Required");
                    if (!double.TryParse(Price, out double p)) return T("Val_Book_Price_Number");
                    if (p < 0) return T("Val_Book_Price_Positive");
                }
                else if (columnName == nameof(PageCount))
                {
                    if (string.IsNullOrWhiteSpace(PageCount)) return T("Val_Book_PageCount_Required");
                    if (!int.TryParse(PageCount, out int pc)) return T("Val_Book_PageCount_Number");
                    if (pc <= 0) return T("Val_Book_PageCount_Positive");
                }
                else if (columnName == nameof(PublisherId))
                {
                    if (PublisherId == null) return T("Val_Book_Publisher_Required");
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

        private void RefreshValidation()
        {
            foreach (var prop in _validatedProperties)
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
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

        public BookDTO()
        {
            TranslationSource.Instance.PropertyChanged += (_, __) => RefreshValidation();
        }

        public BookDTO(Book b)
        {
            TranslationSource.Instance.PropertyChanged += (_, __) => RefreshValidation();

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