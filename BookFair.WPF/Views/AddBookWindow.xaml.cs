using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.DTO;
using BookFair.WPF.Localization;

namespace BookFair.WPF.Views
{
    public partial class AddBookWindow : Window, INotifyPropertyChanged
    {
        public BookDTO Book { get; set; }

        public List<Publisher> Publishers { get; set; }
        public ObservableCollection<AuthorSelectDTO> AuthorsSelect { get; set; }

        private readonly BookController _bookController;

        private string T(string key) => TranslationSource.Instance[key];
        private string L(string msgOrKey)
        {
            var t = T(msgOrKey);
            return t == $"!{msgOrKey}!" ? msgOrKey : t;
        }

        public bool HasSelectedAuthor => AuthorsSelect != null && AuthorsSelect.Any(x => x.IsSelected);
        public bool CanConfirm => Book != null && Book.IsValid && HasSelectedAuthor;
        public Visibility AuthorSelectionErrorVisibility => HasSelectedAuthor ? Visibility.Collapsed : Visibility.Visible;

        public AddBookWindow(BookController bookController)
        {
            InitializeComponent();
            DataContext = this;

            _bookController = bookController;

            Book = new BookDTO();
            Book.IsbnExists = (id, isbn) =>
                _bookController.GetAllBooks().Any(b =>
                    b.Id != id &&
                    string.Equals((b.ISBN ?? "").Trim(), (isbn ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

            Publishers = _bookController.GetAllPublishers();

            var authors = _bookController.GetAllAuthors();
            AuthorsSelect = new ObservableCollection<AuthorSelectDTO>(
                authors.Select(a => new AuthorSelectDTO(a, false))
            );

            if (Book is INotifyPropertyChanged npcBook)
                npcBook.PropertyChanged += (sender, e) => RefreshConfirmState();

            foreach (var item in AuthorsSelect)
            {
                if (item is INotifyPropertyChanged npcItem)
                    npcItem.PropertyChanged += AuthorsSelectItem_PropertyChanged;
            }

            RefreshConfirmState();
        }

        private void AuthorsSelectItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(AuthorSelectDTO.IsSelected))
                RefreshConfirmState();
        }

        private void RefreshConfirmState()
        {
            OnPropertyChanged(nameof(HasSelectedAuthor));
            OnPropertyChanged(nameof(CanConfirm));
            OnPropertyChanged(nameof(AuthorSelectionErrorVisibility));
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Book.IsValid || !HasSelectedAuthor)
                return;

            try
            {
                var authorIds = AuthorsSelect.Where(x => x.IsSelected).Select(x => x.Author.Id).ToList();
                var book = Book.ToBook();

                _bookController.AddBookWithAuthors(book, authorIds);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("Msg_Error_Format"), L(ex.Message)));
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}