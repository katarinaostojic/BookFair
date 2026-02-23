using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace BookFair.WPF.Views
{
    public partial class VisitorAuthorsWindow : Window
    {
        private readonly VisitorController _visitorController;
        private readonly Visitor _visitor;

        public ObservableCollection<Author> Authors { get; } = new();
        public ICollectionView AuthorsView { get; }

        private List<string> _queryParts = new();

        public VisitorAuthorsWindow(VisitorController visitorController, Visitor visitor)
        {
            InitializeComponent();

            _visitorController = visitorController;
            _visitor = visitor;

            VisitorInfoText.Text = string.Format(
                TranslationSource.Instance["VisitorAuthors_InfoFormat"],
                _visitor.MembershipNumberCard,
                _visitor.FirstName,
                _visitor.LastName);

            foreach (var a in _visitorController.GetWishlistAuthors(_visitor.Id))
                Authors.Add(a);

            AuthorsView = CollectionViewSource.GetDefaultView(Authors);
            AuthorsView.Filter = FilterAuthor;

            DataContext = this;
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

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            _queryParts = new();
            AuthorsView.Refresh();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}