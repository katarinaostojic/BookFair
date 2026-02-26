using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using BookFair.WPF.Localization;
using System.Globalization;

namespace BookFair.WPF.Views
{
    public partial class PublisherAuthorsWindow : Window, IObserver
    {
        private readonly BookController _bookController;
        private readonly Publisher _publisher;

        public ObservableCollection<Author> Authors { get; } = new();
        public ICollectionView AuthorsView { get; }
        public Author? SelectedAuthor { get; set; }

        private List<string> _queryParts = new();

        private string T(string key) => TranslationSource.Instance[key];
        private CultureInfo C => TranslationSource.Instance.CurrentCulture;

        public PublisherAuthorsWindow(BookController bookController, Publisher publisher)
        {
            InitializeComponent();

            _bookController = bookController;
            _publisher = publisher;

            PublisherInfoText.Text = string.Format(C, T("Publisher_InfoFormat"), _publisher.PublisherName);

            foreach (var a in _bookController.GetAuthorsByPublisher(_publisher.Id))
                Authors.Add(a);

            AuthorsView = CollectionViewSource.GetDefaultView(Authors);
            AuthorsView.Filter = FilterAuthor;

            DataContext = this;

            RefreshAuthors();

            _bookController.Subscribe(this);
            Closed += (_, __) => _bookController.Unsubscribe(this);
        }

        public void Update()
        {
            RefreshAuthors();
        }

        private void RefreshAuthors()
        {
            Authors.Clear();

            foreach (var a in _bookController.GetAuthorsByPublisher(_publisher.Id))
                Authors.Add(a);

            AuthorsView?.Refresh();
        }


        private bool FilterAuthor(object obj)
        {
            if (obj is not Author a) return false;
            if (_queryParts.Count == 0) return true;

            if (_queryParts.Count == 1)
                return ContainsCI(a.LastName, _queryParts[0]);

            return ContainsCI(a.LastName, _queryParts[0]) && ContainsCI(a.FirstName, _queryParts[1]);
        }

        private static bool ContainsCI(string? text, string needle)
            => text != null && text.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0;

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            _queryParts = (SearchBox.Text ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Take(2)
                .ToList();

            AuthorsView.Refresh();
        }

        private void SetHeadOfPublisher_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAuthor == null)
            {
                MessageBox.Show(T("Msg_SelectAuthor"));
                return;
            }

            // Specifikacija kaže: Najmanje 5 godina iskustva
            if (SelectedAuthor.YearsOfExperience < 5)
            {
                MessageBox.Show(
                    string.Format(C, T("Msg_SetHead_InvalidExperience"),
                        SelectedAuthor.FirstName,
                        SelectedAuthor.LastName,
                        5,
                        SelectedAuthor.YearsOfExperience),
                    T("Msg_SetHead_ErrorTitle"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            // Ako ispunjava uslov, postavljamo ga za šefa
            _publisher.HeadOfPublisher = SelectedAuthor;
            _publisher.AuthorId = SelectedAuthor.Id;

            // Snimamo promene preko kontrolera (pretpostavka da kontroler ima Update metodu)
            _bookController.UpdatePublisher(_publisher);

            MessageBox.Show(string.Format(C, T("Msg_SetHead_Success"), SelectedAuthor.FirstName, SelectedAuthor.LastName));

            // Opciono: Možeš zatvoriti prozor da bi se osvežio prikaz u glavnom prozoru izdavača
            this.Close();
        }
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            _queryParts = new();
            AuthorsView.Refresh();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}