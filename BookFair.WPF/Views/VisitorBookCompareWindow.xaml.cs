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
    public partial class VisitorBookCompareWindow : Window
    {
        private readonly VisitorController _visitorController;

        public List<Book> AllBooks { get; set; }

        public ObservableCollection<Visitor> Group1 { get; } = new();
        public ObservableCollection<Visitor> Group2 { get; } = new();

        public ICollectionView Group1View { get; }
        public ICollectionView Group2View { get; }

        private List<string> _queryParts = new();

        private string T(string key) => TranslationSource.Instance[key];

        public VisitorBookCompareWindow(VisitorController visitorController, List<Book> allBooks)
        {
            InitializeComponent();

            _visitorController = visitorController;
            AllBooks = allBooks;

            Group1View = CollectionViewSource.GetDefaultView(Group1);
            Group1View.Filter = FilterVisitor;

            Group2View = CollectionViewSource.GetDefaultView(Group2);
            Group2View.Filter = FilterVisitor;

            DataContext = this;
        }

        private void Prikazi_Click(object sender, RoutedEventArgs e)
        {
            var book1 = FirstBookCombo.SelectedItem as Book;
            var book2 = SecondBookCombo.SelectedItem as Book;

            if (book1 == null || book2 == null)
            {
                MessageBox.Show(T("Msg_SelectBothBooks"));
                return;
            }

            if (book1.Id == book2.Id)
            {
                MessageBox.Show(T("Msg_SelectDifferentBooks"));
                return;
            }

            Group1.Clear();
            Group2.Clear();

            foreach (var v in _visitorController.GetVisitorsWithBothOnWishlist(book1.Id, book2.Id))
                Group1.Add(v);

            foreach (var v in _visitorController.GetVisitorsBoughtFirstNotSecond(book1.Id, book2.Id))
                Group2.Add(v);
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

            Group1View.Refresh();
            Group2View.Refresh();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = string.Empty;
            _queryParts = new();
            Group1View.Refresh();
            Group2View.Refresh();
        }
    }
}