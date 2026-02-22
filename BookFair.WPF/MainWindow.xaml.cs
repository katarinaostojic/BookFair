using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.WPF.Controllers;
using BookFair.WPF.Views;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Data;

namespace BookFair.WPF
{
    public partial class MainWindow : Window, IObserver
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();

        public AppData AppData { get; private set; }

        public ObservableCollection<Author> Authors { get; set; }
        public Author SelectedAuthor { get; set; }

        public ObservableCollection<Book> Books { get; set; }
        public Book SelectedBook { get; set; }

        public ObservableCollection<Visitor> Visitors { get; set; }
        public Visitor SelectedVisitor { get; set; }

        private string _selectedTabHeader;

        private ICollectionView _authorsView;
        private ICollectionView _booksView;

        private List<string> _authorQueryParts = new();
        private string _bookQuery = string.Empty;

        // Visitor search/sort/paging
        private List<string> _visitorQueryParts = new();
        private int _currentVisitorPage = 1;
        private const int PageSize = 16;
        private List<Visitor> _allFilteredVisitors = new();

        private string _sortColumn = "LastName";
        private ListSortDirection _sortDirection = ListSortDirection.Ascending;

        // AUTHORS paging
        public ObservableCollection<Author> PagedAuthors { get; } = new();
        private int _authorsPageIndex = 0;
        private int _authorsTotalPages = 1;

        // BOOKS paging
        public ObservableCollection<Book> PagedBooks { get; } = new();
        private int _booksPageIndex = 0;
        private int _booksTotalPages = 1;

        // Akceleratori (RoutedCommands)
        public static readonly RoutedUICommand AddCmd =
            new RoutedUICommand("Add", "AddCmd", typeof(MainWindow));

        public static readonly RoutedUICommand EditCmd =
            new RoutedUICommand("Edit", "EditCmd", typeof(MainWindow));

        public static readonly RoutedUICommand DeleteCmd =
            new RoutedUICommand("Delete", "DeleteCmd", typeof(MainWindow));

        public static readonly RoutedUICommand FocusSearchCmd =
            new RoutedUICommand("FocusSearch", "FocusSearchCmd", typeof(MainWindow));

        public static readonly RoutedUICommand CloseCmd =
            new RoutedUICommand("Close", "CloseCmd", typeof(MainWindow));

        private void AddCmd_Executed(object sender, ExecutedRoutedEventArgs e) => AddButton_Click(null, null);
        private void EditCmd_Executed(object sender, ExecutedRoutedEventArgs e) => EditButton_Click(null, null);
        private void DeleteCmd_Executed(object sender, ExecutedRoutedEventArgs e) => DeleteButton_Click(null, null);

        private void FocusSearchCmd_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
        }

        private void CloseCmd_Executed(object sender, ExecutedRoutedEventArgs e) => Close_Click(null, null);

        private void EditCmd_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute =
                (_selectedTabHeader == "Posetioci" && SelectedVisitor != null) ||
                (_selectedTabHeader == "Autori" && SelectedAuthor != null) ||
                (_selectedTabHeader == "Knjige" && SelectedBook != null);
        }

        private void DeleteCmd_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute =
                (_selectedTabHeader == "Posetioci" && SelectedVisitor != null) ||
                (_selectedTabHeader == "Autori" && SelectedAuthor != null) ||
                (_selectedTabHeader == "Knjige" && SelectedBook != null);
        }

        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            // sat u status baru
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, __) => DisplayDateTextBlock.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
            _timer.Start();

            UpdateStatusForCurrentTab();
            UpdateOpenMenuState();

            AppData = new AppData();

            Authors = new ObservableCollection<Author>();
            Books = new ObservableCollection<Book>();
            Visitors = new ObservableCollection<Visitor>();

            _authorsView = CollectionViewSource.GetDefaultView(Authors);
            _authorsView.Filter = AuthorFilter;

            _booksView = CollectionViewSource.GetDefaultView(Books);
            _booksView.Filter = BookFilter;

            _selectedTabHeader = (MainTabs.SelectedItem as TabItem)?.Header?.ToString() ?? "Posetioci";

            AppData.AuthorController.Subscribe(this);
            AppData.BookController.Subscribe(this);
            AppData.VisitorController.Subscribe(this);

            // inicijalno punjenje
            Update();

            RefreshAuthorsPaging(resetToFirstPage: true);
            RefreshBooksPaging(resetToFirstPage: true);
            UpdateVisitorsPageLabel();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var work = SystemParameters.WorkArea;

            Width = work.Width * 0.75;
            Height = work.Height * 0.75;

            Left = work.Left + (work.Width - Width) / 2;
            Top = work.Top + (work.Height - Height) / 2;
        }

        private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStatusForCurrentTab();
            UpdateOpenMenuState();

            if (MainTabs?.SelectedItem is TabItem tab)
                _selectedTabHeader = tab.Header?.ToString();
        }

        private void UpdateStatusForCurrentTab()
        {
            if (MainTabs?.SelectedItem is TabItem tab)
                StatusLeftText.Text = $"Sajam knjiga - {tab.Header}";
        }

        private void UpdateOpenMenuState()
        {
            // Ovi su checkable
            OpenPosetioci.IsChecked = false;
            OpenKnjige.IsChecked = false;
            OpenAutori.IsChecked = false;

            if (MainTabs?.SelectedItem is not TabItem tab) return;

            var header = tab.Header?.ToString();

            if (header == "Posetioci") OpenPosetioci.IsChecked = true;
            else if (header == "Knjige") OpenKnjige.IsChecked = true;
            else if (header == "Autori") OpenAutori.IsChecked = true;
        }

        public void Update()
        {
            // AUTHORS
            Authors.Clear();
            foreach (var a in AppData.AuthorController.GetAllAuthors())
                Authors.Add(a);

            // BOOKS
            Books.Clear();
            foreach (var b in AppData.BookController.GetAllBooks())
                Books.Add(b);

            // VISITORS
            var visitorsFromDb = AppData.VisitorController.GetAllVisitors();

            // 1) filtriranje
            var filtered = visitorsFromDb.Where(v =>
            {
                if (_visitorQueryParts.Count == 0) return true;

                if (_visitorQueryParts.Count == 1)
                    return ContainsCI(v.LastName, _visitorQueryParts[0]);

                if (_visitorQueryParts.Count == 2)
                    return ContainsCI(v.LastName, _visitorQueryParts[0]) &&
                           ContainsCI(v.FirstName, _visitorQueryParts[1]);

                return ContainsCI(v.MembershipNumberCard, _visitorQueryParts[0]) &&
                       ContainsCI(v.FirstName, _visitorQueryParts[1]) &&
                       ContainsCI(v.LastName, _visitorQueryParts[2]);
            });

            // 2) sortiranje
            if (_sortDirection == ListSortDirection.Ascending)
            {
                filtered = _sortColumn switch
                {
                    "FirstName" => filtered.OrderBy(v => v.FirstName),
                    "LastName" => filtered.OrderBy(v => v.LastName),
                    "VisitorStatus" => filtered.OrderBy(v => v.VisitorStatus),
                    "Address" => filtered.OrderBy(v => $"{v.Address.City} {v.Address.Street} {v.Address.Number}"),
                    "MembershipNumberCard" => filtered.OrderBy(v => v.MembershipNumberCard).ThenBy(v => v.CurrentYearOfMembership),
                    _ => filtered.OrderBy(v => v.LastName)
                };
            }
            else
            {
                filtered = _sortColumn switch
                {
                    "FirstName" => filtered.OrderByDescending(v => v.FirstName),
                    "LastName" => filtered.OrderByDescending(v => v.LastName),
                    "VisitorStatus" => filtered.OrderByDescending(v => v.VisitorStatus),
                    "Address" => filtered.OrderByDescending(v => $"{v.Address.City} {v.Address.Street} {v.Address.Number}"),
                    "MembershipNumberCard" => filtered.OrderByDescending(v => v.MembershipNumberCard).ThenByDescending(v => v.CurrentYearOfMembership),
                    _ => filtered.OrderByDescending(v => v.LastName)
                };
            }

            _allFilteredVisitors = filtered.ToList();

            // 3) paginacija posetilaca
            Visitors.Clear();
            var pageItems = _allFilteredVisitors
                .Skip((_currentVisitorPage - 1) * PageSize)
                .Take(PageSize);

            foreach (var v in pageItems)
                Visitors.Add(v);

            _authorsView.Refresh();
            _booksView.Refresh();
            RefreshAuthorsPaging(resetToFirstPage: true);
            RefreshBooksPaging(resetToFirstPage: true);

            UpdateVisitorsPageLabel();
        }

        // AUTHORS paging
        private void RefreshAuthorsPaging(bool resetToFirstPage)
        {
            if (resetToFirstPage) _authorsPageIndex = 0;

            int totalItems = _authorsView.Cast<Author>().Count();
            _authorsTotalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));

            if (_authorsPageIndex >= _authorsTotalPages) _authorsPageIndex = _authorsTotalPages - 1;
            if (_authorsPageIndex < 0) _authorsPageIndex = 0;

            var pageItems = _authorsView.Cast<Author>()
                .Skip(_authorsPageIndex * PageSize)
                .Take(PageSize)
                .ToList();

            PagedAuthors.Clear();
            foreach (var a in pageItems) PagedAuthors.Add(a);

            AuthorsPageLbl.Text = $"{_authorsPageIndex + 1}/{_authorsTotalPages} stranica";
            AuthorsPrevBtn.IsEnabled = _authorsPageIndex > 0;
            AuthorsNextBtn.IsEnabled = _authorsPageIndex < _authorsTotalPages - 1;
        }

        // BOOKS paging
        private void RefreshBooksPaging(bool resetToFirstPage)
        {
            if (resetToFirstPage) _booksPageIndex = 0;

            int totalItems = _booksView.Cast<Book>().Count();
            _booksTotalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));

            if (_booksPageIndex >= _booksTotalPages) _booksPageIndex = _booksTotalPages - 1;
            if (_booksPageIndex < 0) _booksPageIndex = 0;

            var pageItems = _booksView.Cast<Book>()
                .Skip(_booksPageIndex * PageSize)
                .Take(PageSize)
                .ToList();

            PagedBooks.Clear();
            foreach (var b in pageItems) PagedBooks.Add(b);

            BooksPageLbl.Text = $"{_booksPageIndex + 1}/{_booksTotalPages} stranica";
            BooksPrevBtn.IsEnabled = _booksPageIndex > 0;
            BooksNextBtn.IsEnabled = _booksPageIndex < _booksTotalPages - 1;
        }

        // VISITORS paging
        private void UpdateVisitorsPageLabel()
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_allFilteredVisitors.Count / (double)PageSize));
            PageNumberText.Text = $"{_currentVisitorPage}/{totalPages} stranica";

            if (VisitorsPrevBtn != null) VisitorsPrevBtn.IsEnabled = _currentVisitorPage > 1;
            if (VisitorsNextBtn != null) VisitorsNextBtn.IsEnabled = _currentVisitorPage < totalPages;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTabHeader == "Autori")
            {
                var win = new AddAuthorWindow(AppData.AuthorController) { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }

            if (_selectedTabHeader == "Knjige")
            {
                var win = new AddBookWindow(AppData.BookController) { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }

            if (_selectedTabHeader == "Posetioci")
            {
                var win = new AddVisitorWindow(AppData.VisitorController) { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTabHeader == "Autori")
            {
                if (SelectedAuthor == null)
                {
                    MessageBox.Show("Morate selektovati autora za izmenu.");
                    return;
                }

                var win = new EditAuthorWindow(AppData.AuthorController, AppData.BookController, SelectedAuthor);
                win.Owner = this;
                win.ShowDialog();
                Update();
                return;
            }

            if (_selectedTabHeader == "Knjige")
            {
                if (SelectedBook == null)
                {
                    MessageBox.Show("Morate selektovati knjigu za izmenu.");
                    return;
                }

                var win = new EditBookWindow(AppData.BookController, SelectedBook) { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }

            if (_selectedTabHeader == "Posetioci")
            {
                if (SelectedVisitor == null)
                {
                    MessageBox.Show("Morate selektovati posetioca za izmenu.");
                    return;
                }

                var win = new EditVisitorWindow(AppData.VisitorController, AppData.BookController, AppData.VisitorBookDAO, SelectedVisitor)
                { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            switch (MainTabs.SelectedIndex)
            {
                case 0: // POSETIOCI
                    if (SelectedVisitor == null)
                    {
                        MessageBox.Show("Niste izabrali posetioca.");
                        return;
                    }

                    var resultVisitor = MessageBox.Show(
                        $"Da li ste sigurni da želite da obrišete posetioca:\n{SelectedVisitor.FirstName} {SelectedVisitor.LastName}?",
                        "Potvrda brisanja",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (resultVisitor != MessageBoxResult.Yes)
                        break;

                    try
                    {
                        AppData.VisitorController.DeleteVisitor(SelectedVisitor.Id);
                        SelectedVisitor = null;
                        Update();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    break;
                case 1: // AUTORI
                    if (SelectedAuthor == null)
                    {
                        MessageBox.Show("Niste izabrali autora.");
                        return;
                    }

                    var resultAuthor = MessageBox.Show(
                        $"Da li ste sigurni da želite da obrišete autora:\n{SelectedAuthor.FirstName} {SelectedAuthor.LastName}?",
                        "Potvrda brisanja",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (resultAuthor != MessageBoxResult.Yes)
                        break;

                    try
                    {
                        AppData.AuthorController.DeleteAuthor(SelectedAuthor.Id);
                        SelectedAuthor = null;
                        Update();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    break;

                case 2: // KNJIGE
                    if (SelectedBook == null)
                    {
                        MessageBox.Show("Niste izabrali knjigu.");
                        return;
                    }

                    var resultBook = MessageBox.Show(
                        $"Da li ste sigurni da želite da obrišete knjigu:\n{SelectedBook.Title} (ISBN: {SelectedBook.ISBN})?",
                        "Potvrda brisanja",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (resultBook != MessageBoxResult.Yes)
                        break;

                    try
                    {
                        AppData.BookController.DeleteBook(SelectedBook.Id);
                        SelectedBook = null;
                        Update();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    break;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            AppData.AuthorController.Unsubscribe(this);
            AppData.BookController.Unsubscribe(this);
            AppData.VisitorController.Unsubscribe(this);
            Close();
        }

        // Search
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var q = (SearchBox.Text ?? string.Empty).Trim();

            if (_selectedTabHeader == "Autori")
            {
                _authorQueryParts = ParseCommaQuery(q, maxParts: 2);
                _authorsView.Refresh();
                RefreshAuthorsPaging(true);
                return;
            }

            if (_selectedTabHeader == "Knjige")
            {
                _bookQuery = q;
                _booksView.Refresh();
                RefreshBooksPaging(true);
                return;
            }

            if (_selectedTabHeader == "Posetioci")
            {
                _currentVisitorPage = 1;
                _visitorQueryParts = ParseCommaQuery(q, maxParts: 3);
                Update();
                return;
            }
        }

        // Visitor paginacija dugmici
        private void PrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentVisitorPage > 1)
            {
                _currentVisitorPage--;
                Update();
            }
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(_allFilteredVisitors.Count / (double)PageSize));
            if (_currentVisitorPage < totalPages)
            {
                _currentVisitorPage++;
                Update();
            }
        }

        // Author paginacija
        private void AuthorsPrev_Click(object sender, RoutedEventArgs e)
        {
            _authorsPageIndex--;
            RefreshAuthorsPaging(false);
        }

        private void AuthorsNext_Click(object sender, RoutedEventArgs e)
        {
            _authorsPageIndex++;
            RefreshAuthorsPaging(false);
        }

        // Book ppaginacija
        private void BooksPrev_Click(object sender, RoutedEventArgs e)
        {
            _booksPageIndex--;
            RefreshBooksPaging(false);
        }

        private void BooksNext_Click(object sender, RoutedEventArgs e)
        {
            _booksPageIndex++;
            RefreshBooksPaging(false);
        }

        // Sortiranje
        private void VisitorsGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            _sortColumn = e.Column.SortMemberPath;

            _sortDirection = (e.Column.SortDirection == ListSortDirection.Ascending)
                ? ListSortDirection.Descending
                : ListSortDirection.Ascending;

            e.Column.SortDirection = _sortDirection;

            _currentVisitorPage = 1;
            Update();
        }

        private void AuthorsGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            var direction = (e.Column.SortDirection != ListSortDirection.Ascending)
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending;

            _authorsView.SortDescriptions.Clear();
            _authorsView.SortDescriptions.Add(new SortDescription(e.Column.SortMemberPath, direction));
            _authorsView.Refresh();

            e.Column.SortDirection = direction;

            RefreshAuthorsPaging(true);
        }

        private void BooksGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            var direction = (e.Column.SortDirection != ListSortDirection.Ascending)
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending;

            _booksView.SortDescriptions.Clear();
            _booksView.SortDescriptions.Add(new SortDescription(e.Column.SortMemberPath, direction));
            _booksView.Refresh();

            e.Column.SortDirection = direction;

            RefreshBooksPaging(true);
        }

        // Menu open tab
        private void OpenPosetioci_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 0;
        private void OpenAutori_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 1;
        private void OpenKnjige_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 2;
        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            var win = new PublishersWindow(AppData.BookController)
            {
                Owner = this
            };
            win.ShowDialog();
        }

        // Filteri
        private bool AuthorFilter(object item)
        {
            if (item is not Author a) return false;

            if (_authorQueryParts.Count == 0) return true;

            if (_authorQueryParts.Count == 1)
                return ContainsCI(a.LastName, _authorQueryParts[0]);

            return ContainsCI(a.LastName, _authorQueryParts[0]) &&
                   ContainsCI(a.FirstName, _authorQueryParts[1]);
        }

        private bool BookFilter(object item)
        {
            if (item is not Book b) return false;

            if (string.IsNullOrWhiteSpace(_bookQuery)) return true;

            return ContainsCI(b.Title, _bookQuery) || ContainsCI(b.ISBN, _bookQuery);
        }

        private static List<string> ParseCommaQuery(string q, int maxParts)
        {
            if (string.IsNullOrWhiteSpace(q)) return new List<string>();

            return q.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => s.Length > 0)
                    .Take(maxParts)
                    .ToList();
        }

        private static bool ContainsCI(string source, string value)
        {
            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(value))
                return false;

            return source.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // posetilac_autori
        private void OpenVisitorAuthors_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedVisitor == null)
            {
                MessageBox.Show("Morate selektovati posetioca.");
                return;
            }

            var win = new VisitorAuthorsWindow(AppData.VisitorController, SelectedVisitor)
            {
                Owner = this
            };
            win.ShowDialog();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var w = new AboutWindow { Owner = this };
            w.ShowDialog();
        }
    }
}