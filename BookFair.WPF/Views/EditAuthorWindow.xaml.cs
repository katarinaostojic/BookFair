using System;
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.DTO;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using BookFair.WPF.Views;
using BookFair.WPF.Localization;

namespace BookFair.WPF.Views
{
    public partial class EditAuthorWindow : Window
    {
        public AuthorDTO Author { get; set; }

        public ObservableCollection<BookSelectDTO> AuthorBooks { get; set; }
        public Book SelectedBook { get; set; }

        private readonly AuthorController _authorController;
        private readonly BookController _bookController;
        private readonly int _authorId;
        private readonly int _addressId;

        private string T(string key) => TranslationSource.Instance[key];
        private string L(string msgOrKey)
        {
            var t = T(msgOrKey);
            return t == $"!{msgOrKey}!" ? msgOrKey : t;
        }

        public EditAuthorWindow(AuthorController authorController, BookController bookController, Author selectedAuthor)
        {
            InitializeComponent();
            DataContext = this;

            _authorController = authorController;
            _bookController = bookController;

            _authorId = selectedAuthor.Id;
            _addressId = selectedAuthor.AddressId;

            Author = new AuthorDTO(selectedAuthor);
            Author.IdCardExists = (id, lk) =>
                _authorController.GetAllAuthors().Any(a =>
                    a.Id != id &&
                    string.Equals((a.IdCardNumber ?? "").Trim(), (lk ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

            var books = selectedAuthor.Books ?? new List<Book>();
            AuthorBooks = new ObservableCollection<BookSelectDTO>(books.Select(b => new BookSelectDTO(b)));
        }

        private void AddBookToAuthor_Click(object sender, RoutedEventArgs e)
        {
            var allBooks = _bookController.GetAllBooks();

            var booksToSelect = allBooks
                .Where(b => !AuthorBooks.Any(ab => ab.Book.ISBN == b.ISBN))
                .Select(b => new BookSelectDTO(b))
                .ToList();

            var selectDialog = new BookSelectionWindow(booksToSelect);
            selectDialog.Owner = this;

            if (selectDialog.ShowDialog() == true)
            {
                var selectedBooks = booksToSelect
                    .Where(dto => dto.IsSelected)
                    .Select(dto => dto.Book)
                    .ToList();

                foreach (var book in selectedBooks)
                    AuthorBooks.Add(new BookSelectDTO(book));
            }
        }

        private void RemoveBookFromAuthor_Click(object sender, RoutedEventArgs e)
        {
            var booksToRemove = AuthorBooks.Where(dto => dto.IsSelected).ToList();

            if (booksToRemove.Count == 0)
            {
                MessageBox.Show(T("EditAuthor_Msg_SelectBookToRemove"));
                return;
            }

            foreach (var dto in booksToRemove)
            {
                var book = dto.Book;
                bool isOnlyAuthor = book.Authors != null
                    && book.Authors.Count == 1
                    && book.Authors[0].Id == _authorId;

                if (isOnlyAuthor)
                {
                    MessageBox.Show(string.Format(T("EditAuthor_Msg_CannotRemoveOnlyAuthor"), book.Title));
                    return;
                }
            }

            var confirmWindow = new ConfirmRemoveBookWindow();
            confirmWindow.Owner = this;

            if (confirmWindow.ShowDialog() == true)
            {
                foreach (var dto in booksToRemove)
                    AuthorBooks.Remove(dto);
            }
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var book in AuthorBooks)
                book.IsSelected = true;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Author.IsValid)
            {
                MessageBox.Show(T("EditAuthor_Msg_Invalid"));
                return;
            }

            try
            {
                var updatedAddress = Author.ToAddress();
                updatedAddress.Id = _addressId;

                var updatedAuthor = Author.ToAuthor(_addressId);
                updatedAuthor.Id = _authorId;
                updatedAuthor.AddressId = _addressId;

                updatedAuthor.Books = AuthorBooks.Select(dto => dto.Book).ToList();

                _authorController.UpdateAuthor(updatedAuthor, updatedAddress);

                _bookController.Notify();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(T("Msg_Error_Format"), L(ex.Message)));
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}