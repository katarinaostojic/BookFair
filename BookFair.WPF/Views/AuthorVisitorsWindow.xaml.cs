using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.Localization;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace BookFair.WPF.Views
{
    public partial class AuthorVisitorsWindow : Window
    {
        private readonly VisitorController _visitorController;
        private readonly Author _author;

        public ObservableCollection<Visitor> Visitors { get; } = new();
        public ICollectionView VisitorsView { get; }

        private List<string> _queryParts = new();

        private string T(string key) => TranslationSource.Instance[key];

        public AuthorVisitorsWindow(VisitorController visitorController, Author author)
        {
            InitializeComponent();

            _visitorController = visitorController;
            _author = author;

            AuthorInfoText.Text = string.Format(T("AuthorVisitors_InfoFormat"), _author.FirstName, _author.LastName);

            foreach (var v in _visitorController.GetVisitorsByAuthorWishlist(_author.Id))
                Visitors.Add(v);

            VisitorsView = CollectionViewSource.GetDefaultView(Visitors);
            VisitorsView.Filter = FilterVisitor;

            DataContext = this;
        }

        private bool FilterVisitor(object obj)
        {
            if (obj is not Visitor v) return false;
            if (_queryParts.Count == 0) return true;

            if (_queryParts.Count == 1)
                return ContainsCI(v.LastName, _queryParts[0]);

            if (_queryParts.Count == 2)
                return ContainsCI(v.LastName, _queryParts[0]) && ContainsCI(v.FirstName, _queryParts[1]);

            return ContainsCI(v.MembershipNumberCard, _queryParts[0])
                && ContainsCI(v.FirstName, _queryParts[1])
                && ContainsCI(v.LastName, _queryParts[2]);
        }

        private static bool ContainsCI(string? text, string needle)
            => text != null && text.IndexOf(needle, System.StringComparison.OrdinalIgnoreCase) >= 0;

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            _queryParts = (SearchBox.Text ?? string.Empty)
                .Split(',', System.StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Take(3)
                .ToList();

            VisitorsView.Refresh();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            _queryParts = new();
            VisitorsView.Refresh();
        }

        

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}