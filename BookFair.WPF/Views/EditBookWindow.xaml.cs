using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.DTO;
using BookFair.Core.Observer;
using BookFair.WPF.Localization;

namespace BookFair.WPF.Views
{
    public partial class EditBookWindow : Window, INotifyPropertyChanged, IObserver
    {
        public BookDTO Book { get; set; }

        public List<Publisher> Publishers { get; set; }
        public ObservableCollection<AuthorSelectDTO> AuthorsSelect { get; set; }

        private readonly BookController _bookController;
        private readonly int _bookId;

        private string T(string key) => TranslationSource.Instance[key];
        private string L(string msgOrKey)
        {
            var t = T(msgOrKey);
            return t == $"!{msgOrKey}!" ? msgOrKey : t;
        }

        public bool HasSelectedAuthor => AuthorsSelect != null && AuthorsSelect.Any(x => x.IsSelected);
        public bool CanConfirm => Book != null && Book.IsValid && HasSelectedAuthor;
        public Visibility AuthorSelectionErrorVisibility => HasSelectedAuthor ? Visibility.Collapsed : Visibility.Visible;

        public EditBookWindow(BookController bookController, Book selectedBook)
        {
            InitializeComponent();
            DataContext = this;

            _bookController = bookController;
            _bookId = selectedBook.Id;

            _bookController.Subscribe(this);
            this.Closed += (s, e) => _bookController.Unsubscribe(this);

            Book = new BookDTO(selectedBook);
            Book.IsbnExists = (id, isbn) =>
                _bookController.GetAllBooks().Any(b =>
                    b.Id != id &&
                    string.Equals((b.ISBN ?? "").Trim(), (isbn ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

            Publishers = _bookController.GetAllPublishers();

            var existingIds = (selectedBook.Authors ?? new List<Author>())
                .Select(a => a.Id)
                .ToHashSet();

            var authors = _bookController.GetAllAuthors();
            AuthorsSelect = new ObservableCollection<AuthorSelectDTO>(
                authors.Select(a => new AuthorSelectDTO(a, existingIds.Contains(a.Id)))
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

                var updated = Book.ToBook();
                updated.Id = _bookId;

                _bookController.UpdateBookWithAuthors(updated, authorIds);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("Msg_Error_Format"), L(ex.Message)));
            }
        }

        public void Update()
        {
            var freshBook = _bookController.GetAllBooks().FirstOrDefault(b => b.Id == _bookId);
            if (freshBook != null)
            {
                _bookController.SyncAuthors(freshBook);

                var existingIds = (freshBook.Authors ?? new List<Author>())
                    .Select(a => a.Id)
                    .ToHashSet();

                var authors = _bookController.GetAllAuthors();

                AuthorsSelect = new ObservableCollection<AuthorSelectDTO>(
                    authors.Select(a => new AuthorSelectDTO(a, existingIds.Contains(a.Id)))
                );

                foreach (var item in AuthorsSelect)
                    item.PropertyChanged += AuthorsSelectItem_PropertyChanged;

                OnPropertyChanged(nameof(AuthorsSelect));
                RefreshConfirmState();
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}