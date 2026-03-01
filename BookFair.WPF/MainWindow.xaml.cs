using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.WPF.Controllers;
using BookFair.WPF.Localization;
using BookFair.WPF.Views;
using BookFair.WPF.Services;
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
using System.Globalization;
using BookFair.WPF.DTO;

namespace BookFair.WPF
{
    public partial class MainWindow : Window, IObserver
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();

        public AppData AppData { get; private set; }

        public ObservableCollection<AuthorDTO> Authors { get; set; }
        public AuthorDTO SelectedAuthor { get; set; }

        public ObservableCollection<BookDTO> Books { get; set; }
        public BookDTO SelectedBook { get; set; }

        public ObservableCollection<Visitor> Visitors { get; set; }
        public Visitor SelectedVisitor { get; set; }

        private int ActiveTabIndex => MainTabs?.SelectedIndex >= 0 ? MainTabs.SelectedIndex : 0;

        private ICollectionView _authorsView;
        private ICollectionView _booksView;

        private List<string> _authorQueryParts = new();
        private string _bookQuery = string.Empty;

        // Visitor search/sort/paging
        private List<string> _visitorQueryParts = new();
        private int _visitorsPageIndex = 0;
        private const int PageSize = 16;
        private List<Visitor> _allFilteredVisitors = new();

        private string _sortColumn = "LastName";
        private ListSortDirection _sortDirection = ListSortDirection.Ascending;

        // AUTHORS paging
        public ObservableCollection<AuthorDTO> PagedAuthors { get; } = new();
        private int _authorsPageIndex = 0;
        private int _authorsTotalPages = 1;

        // BOOKS paging
        public ObservableCollection<BookDTO> PagedBooks { get; } = new();
        private int _booksPageIndex = 0;
        private int _booksTotalPages = 1;

        // Akceleratori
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

        private string T(string key) => TranslationSource.Instance[key];

        private void EditCmd_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute =
                (ActiveTabIndex == 0 && SelectedVisitor != null) ||
                (ActiveTabIndex == 1 && SelectedAuthor != null) ||
                (ActiveTabIndex == 2 && SelectedBook != null);
        }

        private void DeleteCmd_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute =
                (ActiveTabIndex == 0 && SelectedVisitor != null) ||
                (ActiveTabIndex == 1 && SelectedAuthor != null) ||
                (ActiveTabIndex == 2 && SelectedBook != null);
        }

        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            // sat u status baru
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, __) =>
            {
                var fmt = T("Status_DateTime_Format");
                DisplayDateTextBlock.Text = DateTime.Now.ToString(fmt, TranslationSource.Instance.CurrentCulture);
            };
            _timer.Start();

            AppData = new AppData();

            Authors = new ObservableCollection<AuthorDTO>();
            Books = new ObservableCollection<BookDTO>();
            Visitors = new ObservableCollection<Visitor>();

            _authorsView = CollectionViewSource.GetDefaultView(Authors);
            _authorsView.Filter = AuthorFilter;

            _booksView = CollectionViewSource.GetDefaultView(Books);
            _booksView.Filter = BookFilter;

            RefreshLocalizedRuntimeText();

            AppData.AuthorController.Subscribe(this);
            AppData.BookController.Subscribe(this);
            AppData.VisitorController.Subscribe(this);

            // inicijalno punjenje
            Update();

            RefreshAuthorsPaging(resetToFirstPage: true);
            RefreshBooksPaging(resetToFirstPage: true);
            RefreshVisitorsPaging(resetToFirstPage: true);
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

            CommandManager.InvalidateRequerySuggested();
        }

        private void UpdateStatusForCurrentTab()
        {
            var title = T("App_Title");
            var tabName = ActiveTabIndex switch
            {
                0 => T("Tab_Visitors"),
                1 => T("Tab_Authors"),
                2 => T("Tab_Books"),
                _ => ""
            };

            StatusLeftText.Text = string.Format(T("Status_Format"), title, tabName);
        }

        private void UpdateOpenMenuState()
        {
            OpenPosetioci.IsChecked = false;
            OpenKnjige.IsChecked = false;
            OpenAutori.IsChecked = false;

            if (MainTabs == null) return;

            if (ActiveTabIndex == 0) OpenPosetioci.IsChecked = true;
            else if (ActiveTabIndex == 2) OpenKnjige.IsChecked = true;
            else if (ActiveTabIndex == 1) OpenAutori.IsChecked = true;
        }

        private void RefreshLocalizedRuntimeText()
        {
            UpdateStatusForCurrentTab();
            UpdateOpenMenuState();

            RefreshVisitorsPaging(resetToFirstPage: false);
            RefreshAuthorsPaging(resetToFirstPage: false);
            RefreshBooksPaging(resetToFirstPage: false);

            var fmt = T("Status_DateTime_Format");
            DisplayDateTextBlock.Text = DateTime.Now.ToString(fmt, TranslationSource.Instance.CurrentCulture);
        }

        public void Update()
        {
            Authors.Clear();
            foreach (var a in AppData.AuthorController.GetAllAuthors())
                Authors.Add(new AuthorDTO(a));

            Books.Clear();
            foreach (var b in AppData.BookController.GetAllBooks())
                Books.Add(new BookDTO(b));

            var visitorsFromDb = AppData.VisitorController.GetAllVisitors();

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

            filtered = SortService.SortVisitors(filtered, _sortColumn, _sortDirection);

            _allFilteredVisitors = filtered.ToList();

            RefreshVisitorsPaging(resetToFirstPage: false);

            _authorsView.Refresh();
            _booksView.Refresh();
            RefreshAuthorsPaging(resetToFirstPage: true);
            RefreshBooksPaging(resetToFirstPage: true);
        }

        private void RefreshVisitorsPaging(bool resetToFirstPage)
        {
            if (resetToFirstPage) _visitorsPageIndex = 0;

            Visitors.Clear();
            var pageItems = PagingService.Page(_allFilteredVisitors, ref _visitorsPageIndex, PageSize, out int totalPages);

            foreach (var v in pageItems)
                Visitors.Add(v);

            PageNumberText.Text = string.Format(T("Paging_PageFormat"), _visitorsPageIndex + 1, totalPages);
            if (VisitorsPrevBtn != null) VisitorsPrevBtn.IsEnabled = _visitorsPageIndex > 0;
            if (VisitorsNextBtn != null) VisitorsNextBtn.IsEnabled = _visitorsPageIndex < totalPages - 1;
        }

        private void RefreshAuthorsPaging(bool resetToFirstPage)
        {
            if (resetToFirstPage) _authorsPageIndex = 0;

            var pageItems = PagingService.Page(_authorsView.Cast<AuthorDTO>(), ref _authorsPageIndex, PageSize, out _authorsTotalPages);

            PagedAuthors.Clear();
            foreach (var a in pageItems) PagedAuthors.Add(a);

            AuthorsPageLbl.Text = string.Format(T("Paging_PageFormat"), _authorsPageIndex + 1, _authorsTotalPages);
            AuthorsPrevBtn.IsEnabled = _authorsPageIndex > 0;
            AuthorsNextBtn.IsEnabled = _authorsPageIndex < _authorsTotalPages - 1;
        }

        private void RefreshBooksPaging(bool resetToFirstPage)
        {
            if (resetToFirstPage) _booksPageIndex = 0;

            var pageItems = PagingService.Page(_booksView.Cast<BookDTO>(), ref _booksPageIndex, PageSize, out _booksTotalPages);

            PagedBooks.Clear();
            foreach (var b in pageItems) PagedBooks.Add(b);

            BooksPageLbl.Text = string.Format(T("Paging_PageFormat"), _booksPageIndex + 1, _booksTotalPages);
            BooksPrevBtn.IsEnabled = _booksPageIndex > 0;
            BooksNextBtn.IsEnabled = _booksPageIndex < _booksTotalPages - 1;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ActiveTabIndex == 1)
            {
                var win = new AddAuthorWindow(AppData.AuthorController) { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }

            if (ActiveTabIndex == 2)
            {
                var win = new AddBookWindow(AppData.BookController) { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }

            if (ActiveTabIndex == 0)
            {
                var win = new AddVisitorWindow(AppData.VisitorController) { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ActiveTabIndex == 1)
            {
                if (SelectedAuthor == null)
                {
                    MessageBox.Show(T("Msg_SelectAuthorForEdit"));
                    return;
                }

                var author = AppData.AuthorController.GetAllAuthors()
                .First(a => a.Id == SelectedAuthor.Id);      // dohvati model po ID-u iz DTO-a
                var win = new EditAuthorWindow(AppData.AuthorController, AppData.BookController, author);
                win.Owner = this;
                win.ShowDialog();
                Update();
                return;
            }

            if (ActiveTabIndex == 2)
            {
                if (SelectedBook == null)
                {
                    MessageBox.Show(T("Msg_SelectBookForEdit"));
                    return;
                }

                var book = AppData.BookController.GetAllBooks()
                .First(b => b.Id == SelectedBook.Id);
                var win = new EditBookWindow(AppData.BookController, book)
                { Owner = this };
                win.ShowDialog();
                Update();
                return;
            }

            if (ActiveTabIndex == 0)
            {
                if (SelectedVisitor == null)
                {
                    MessageBox.Show(T("Msg_SelectVisitorForEdit"));
                    return;
                }

                var win = new EditVisitorWindow(AppData.VisitorController, AppData.BookController, SelectedVisitor)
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
                case 0:
                    if (SelectedVisitor == null)
                    {
                        MessageBox.Show(T("Msg_NotSelectedVisitor"));
                        return;
                    }

                    var resultVisitor = MessageBox.Show(
                        string.Format(T("Msg_DeleteVisitor_Confirm"), SelectedVisitor.FirstName, SelectedVisitor.LastName),
                        T("Msg_DeleteConfirm_Title"),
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

                case 1:
                    if (SelectedAuthor == null)
                    {
                        MessageBox.Show(T("Msg_NotSelectedAuthor"));
                        return;
                    }

                    var resultAuthor = MessageBox.Show(
                        string.Format(T("Msg_DeleteAuthor_Confirm"), SelectedAuthor.FirstName, SelectedAuthor.LastName),
                        T("Msg_DeleteConfirm_Title"),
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
                        var msg = T(ex.Message);
                        if (string.IsNullOrWhiteSpace(msg)) msg = ex.Message;
                        MessageBox.Show(string.Format(T("Msg_Error_Format"), msg));
                    }
                    break;

                case 2:
                    if (SelectedBook == null)
                    {
                        MessageBox.Show(T("Msg_NotSelectedBook"));
                        return;
                    }

                    var resultBook = MessageBox.Show(
                        string.Format(T("Msg_DeleteBook_Confirm"), SelectedBook.Title, SelectedBook.ISBN),
                        T("Msg_DeleteConfirm_Title"),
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
                        var msg = T(ex.Message);
                        if (string.IsNullOrWhiteSpace(msg)) msg = ex.Message;
                        MessageBox.Show(string.Format(T("Msg_Error_Format"), msg));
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

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var q = (SearchBox.Text ?? string.Empty).Trim();

            if (ActiveTabIndex == 1)
            {
                _authorQueryParts = ParseCommaQuery(q, maxParts: 2);
                _authorsView.Refresh();
                RefreshAuthorsPaging(true);
                return;
            }

            if (ActiveTabIndex == 2)
            {
                _bookQuery = q;
                _booksView.Refresh();
                RefreshBooksPaging(true);
                return;
            }

            if (ActiveTabIndex == 0)
            {
                _visitorsPageIndex = 0;
                _visitorQueryParts = ParseCommaQuery(q, maxParts: 3);
                Update();
                return;
            }
        }

        private void PrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_visitorsPageIndex > 0)
            {
                _visitorsPageIndex--;
                RefreshVisitorsPaging(false);
            }
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = PagingService.GetTotalPages(_allFilteredVisitors.Count, PageSize);
            if (_visitorsPageIndex < totalPages - 1)
            {
                _visitorsPageIndex++;
                RefreshVisitorsPaging(false);
            }
        }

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

        private void VisitorsGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            _sortColumn = e.Column.SortMemberPath;
            _sortDirection = SortService.Toggle(e.Column.SortDirection);
            e.Column.SortDirection = _sortDirection;

            _visitorsPageIndex = 0;
            Update();
        }

        private void AuthorsGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            var direction = SortService.Toggle(e.Column.SortDirection);
            SortService.ApplySort(_authorsView, e.Column.SortMemberPath, direction);
            _authorsView.Refresh();

            e.Column.SortDirection = direction;
            RefreshAuthorsPaging(true);
        }

        private void BooksGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            var direction = SortService.Toggle(e.Column.SortDirection);
            SortService.ApplySort(_booksView, e.Column.SortMemberPath, direction);
            _booksView.Refresh();

            e.Column.SortDirection = direction;
            RefreshBooksPaging(true);
        }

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

        private bool AuthorFilter(object item)
        {
            if (item is not AuthorDTO a) return false;

            if (_authorQueryParts.Count == 0) return true;

            if (_authorQueryParts.Count == 1)
                return ContainsCI(a.LastName, _authorQueryParts[0]);

            return ContainsCI(a.LastName, _authorQueryParts[0]) &&
                   ContainsCI(a.FirstName, _authorQueryParts[1]);
        }

        private bool BookFilter(object item)
        {
            if (item is not BookDTO b) return false;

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

        private void OpenVisitorAuthors_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedVisitor == null)
            {
                MessageBox.Show(T("Msg_SelectVisitor"));
                return;
            }

            var win = new VisitorAuthorsWindow(AppData.VisitorController, SelectedVisitor)
            {
                Owner = this
            };
            win.ShowDialog();
        }

        private void OpenAuthorVisitors_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAuthor == null)
            {
                MessageBox.Show(T("Msg_SelectAuthor"));
                return;
            }

            var author = AppData.AuthorController.GetAllAuthors()
            .First(a => a.Id == SelectedAuthor.Id);
            var win = new AuthorVisitorsWindow(AppData.VisitorController, author)
            {
                Owner = this
            };
            win.ShowDialog();
        }

        private void OpenVisitorBookCompare_Click(object sender, RoutedEventArgs e)
        {
            var allBooks = AppData.BookController.GetAllBooks();
            var win = new VisitorBookCompareWindow(AppData.VisitorController, allBooks)
            {
                Owner = this
            };
            win.ShowDialog();
        }

        private void SRB_Click(object sender, RoutedEventArgs e)
        {
            TranslationSource.Instance.CurrentCulture = new CultureInfo("sr-Latn-RS");
            CultureInfo.DefaultThreadCurrentCulture = TranslationSource.Instance.CurrentCulture;
            CultureInfo.DefaultThreadCurrentUICulture = TranslationSource.Instance.CurrentCulture;
            RefreshLocalizedRuntimeText();
        }

        private void ENG_Click(object sender, RoutedEventArgs e)
        {
            TranslationSource.Instance.CurrentCulture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = TranslationSource.Instance.CurrentCulture;
            CultureInfo.DefaultThreadCurrentUICulture = TranslationSource.Instance.CurrentCulture;
            RefreshLocalizedRuntimeText();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var w = new AboutWindow { Owner = this };
            w.ShowDialog();
        }

        public static readonly RoutedUICommand ToggleLangCmd =
        new RoutedUICommand("Toggle language", "ToggleLangCmd", typeof(MainWindow));

        private void ToggleLangCmd_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            var name = Localization.TranslationSource.Instance.CurrentCulture?.Name ?? "";

            if (name.StartsWith("en"))
                SRB_Click(null, null);
            else
                ENG_Click(null, null);
        }
    }
}