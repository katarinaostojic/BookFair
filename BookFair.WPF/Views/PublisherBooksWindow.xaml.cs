using BookFair.Core.Controllers;
using BookFair.Core.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using BookFair.WPF.Localization;
using System.Globalization;

namespace BookFair.WPF.Views
{
    public partial class PublisherBooksWindow : Window
    {
        private readonly BookController _bookController;
        private readonly Publisher _publisher;

        public ObservableCollection<Book> Books { get; } = new();
        public ICollectionView BooksView { get; }

        private string _query = string.Empty;

        private string T(string key) => TranslationSource.Instance[key];
        private CultureInfo C => TranslationSource.Instance.CurrentCulture;

        public PublisherBooksWindow(BookController bookController, Publisher publisher)
        {
            InitializeComponent();

            _bookController = bookController;
            _publisher = publisher;

            PublisherInfoText.Text = string.Format(C, T("Publisher_InfoFormat"), _publisher.PublisherName);

            foreach (var b in _bookController.GetBooksByPublisher(_publisher.Id))
                Books.Add(b);

            BooksView = CollectionViewSource.GetDefaultView(Books);
            BooksView.Filter = FilterBook;

            DataContext = this;
        }

        private bool FilterBook(object obj)
        {
            if (obj is not Book b) return false;
            if (string.IsNullOrWhiteSpace(_query)) return true;

            return ContainsCI(b.Title, _query) || ContainsCI(b.ISBN, _query);
        }

        private static bool ContainsCI(string? source, string value)
            => !string.IsNullOrWhiteSpace(source) &&
               source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            _query = (SearchBox.Text ?? string.Empty).Trim();
            BooksView.Refresh();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            _query = string.Empty;
            BooksView.Refresh();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}