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
        private ICollectionView _visitorsView;

        private List<string> _authorQueryParts = new();
        private string _bookQuery = string.Empty;
        private List<string> _visitorQueryParts = new();

        private int _currentVisitorPage = 1;
        private const int PageSize = 16;
        private List<Visitor> _allFilteredVisitors = new();

        private string _sortColumn = "LastName"; // Podrazumevana kolona za sortiranje
        private ListSortDirection _sortDirection = ListSortDirection.Ascending;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            // sat u status baru
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, __) =>
            {
                DisplayDateTextBlock.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
            };
            _timer.Start();

            // inicijalno upiši koji je tab aktivan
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

            _visitorsView = CollectionViewSource.GetDefaultView(Visitors);
            //_visitorsView.Filter = VisitorFilter;

            _selectedTabHeader = (MainTabs.SelectedItem as TabItem)?.Header?.ToString() ?? "Posetioci";

            AppData.AuthorController.Subscribe(this);
            AppData.BookController.Subscribe(this);
            AppData.VisitorController.Subscribe(this);

            // inicijalno punjenje
            Update();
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
            {
                _selectedTabHeader = tab.Header?.ToString();
            }

        }

        private void UpdateStatusForCurrentTab()
        {
            if (MainTabs?.SelectedItem is TabItem tab)
                StatusLeftText.Text = $"Sajam knjiga - {tab.Header}";
        }

        private void UpdateOpenMenuState()
        {
            OpenPosetioci.IsChecked = false;
            OpenKnjige.IsChecked = false;
            OpenAutori.IsChecked = false;
            OpenIzdavaci.IsChecked = false;

            if (MainTabs?.SelectedItem is not TabItem tab) return;

            var header = tab.Header?.ToString();

            if (header == "Posetioci") OpenPosetioci.IsChecked = true;
            else if (header == "Knjige") OpenKnjige.IsChecked = true;
            else if (header == "Autori") OpenAutori.IsChecked = true;
            else if (header == "Izdavači") OpenIzdavaci.IsChecked = true;
        }

        public void Update()
        {
            Authors.Clear();
            foreach (var a in AppData.AuthorController.GetAllAuthors())
            {
                Authors.Add(a);
            }

            Books.Clear();
            foreach (var b in AppData.BookController.GetAllBooks())
            {
                Books.Add(b);
            }

            // za posetioca
            var visitorsFromDb = AppData.VisitorController.GetAllVisitors();

            // 1. Filtriranje
            var filtered = visitorsFromDb.Where(v => {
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

            // 2. Sortiranje (na osnovu selektovane kolone u tabeli)
            if (_sortDirection == ListSortDirection.Ascending)
            {
                filtered = _sortColumn switch
                {
                    "FirstName" => filtered.OrderBy(v => v.FirstName),
                    "LastName" => filtered.OrderBy(v => v.LastName),
                    "VisitorStatus" => filtered.OrderBy(v => v.VisitorStatus), // R pre V
                    "Address" => filtered.OrderBy(v => $"{v.Address.City} {v.Address.Street} {v.Address.Number}"), // Leksikografski
                    "MembershipNumberCard" => filtered.OrderBy(v => v.MembershipNumberCard).ThenBy(v => v.CurrentYearOfMembership), // Ako je broj isti, gleda godinu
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

            // 3. Paginacija (Prikazivanje samo 16 entiteta za trenutnu stranu)
            Visitors.Clear();
            var pageItems = _allFilteredVisitors
                            .Skip((_currentVisitorPage - 1) * PageSize)
                            .Take(PageSize);

            foreach (var v in pageItems)
            {
                Visitors.Add(v);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTabHeader == "Autori")
            {
                var win = new AddAuthorWindow(AppData.AuthorController);
                win.Owner = this;
                win.ShowDialog();
                Update();
                return;
            }

            if (_selectedTabHeader == "Knjige")
            {
                var win = new AddBookWindow(AppData.BookController);
                win.Owner = this;
                win.ShowDialog();
                Update();
                return;
            }

            if (_selectedTabHeader == "Posetioci")
            {
                var win = new AddVisitorWindow(AppData.VisitorController);
                win.Owner = this;
                win.ShowDialog();
                Update(); // Ovo osvežava tabelu čim zatvoriš prozor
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

                var win = new EditBookWindow(AppData.BookController, SelectedBook);
                win.Owner = this;
                win.ShowDialog();
                Update();
                return;
            }

            if (_selectedTabHeader == "Posetioci")
            {
                if (SelectedVisitor == null) // Proveri da li si definisao ovaj property u MainWindow-u
                {
                    MessageBox.Show("Morate selektovati posetioca za izmenu.");
                    return;
                }

                var win = new EditVisitorWindow(AppData.VisitorController, AppData.BookController, AppData.VisitorBookDAO, SelectedVisitor);
                win.Owner = this;
                win.ShowDialog();
                Update();
                return;
            }
        }


        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var q = (SearchBox.Text ?? string.Empty).Trim();

            if (_selectedTabHeader == "Autori")
            {
                // 1 ili 2 reči, razdvojene zarezom
                _authorQueryParts = ParseCommaQuery(q, maxParts: 2);
                _authorsView.Refresh();
                return;
            }

            if (_selectedTabHeader == "Knjige")
            {
                // deo naziva ili deo ISBN
                _bookQuery = q;
                _booksView.Refresh();
                return;
            }

            //Nenade ovde radis posetioce
            if (_selectedTabHeader == "Posetioci")
            {
                _currentVisitorPage = 1;
                _visitorQueryParts = ParseCommaQuery(q, maxParts: 3);
                Update();
                return;
            }
        }

        private void PrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (_currentVisitorPage > 1)
            {
                _currentVisitorPage--;
                Update();
                PageNumberText.Text = $"Strana {_currentVisitorPage}";
            }
        }

        private void NextPage_Click(object sender, RoutedEventArgs e)
        {
            // Proveravamo da li postoji sledeća stranica
            if (_currentVisitorPage * PageSize < _allFilteredVisitors.Count)
            {
                _currentVisitorPage++;
                Update();
                PageNumberText.Text = $"Strana {_currentVisitorPage}";
            }
        }

        private void VisitorsGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            // 1. Isključujemo automatsko sortiranje jer mi to radimo ručno nad celom listom (zbog paginacije)
            e.Handled = true;

            // 2. Uzimamo ime kolone (SortMemberPath mora da se poklapa sa imenom property-ja u modelu)
            _sortColumn = e.Column.SortMemberPath;

            // 3. Menjamo smer (ako je bilo Asc, ide Desc i obrnuto)
            _sortDirection = (e.Column.SortDirection == ListSortDirection.Ascending)
                             ? ListSortDirection.Descending
                             : ListSortDirection.Ascending;

            // 4. Postavljamo vizuelnu strelicu u zaglavlju
            e.Column.SortDirection = _sortDirection;

            // 5. Resetujemo na prvu stranu i osvežavamo prikaz
            _currentVisitorPage = 1;
            PageNumberText.Text = "Strana 1";
            Update();
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 0;
        private void OpenAutori_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 1;
        private void OpenKnjige_Click(object sender, RoutedEventArgs e) => MainTabs.SelectedIndex = 2;
        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Tab Izdavači jos nije dodat.");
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


        //search parsiranje
        private bool AuthorFilter(object item)
        {
            if (item is not Author a) return false;

            // nema upita => prikazi sve
            if (_authorQueryParts.Count == 0) return true;

            // Jedna reč => prezime sadrži reč
            if (_authorQueryParts.Count == 1)
                return ContainsCI(a.LastName, _authorQueryParts[0]);

            // Dve reči => prezime sadrži prvu, ime sadrži drugu
            return ContainsCI(a.LastName, _authorQueryParts[0]) &&
                   ContainsCI(a.FirstName, _authorQueryParts[1]);
        }

        private bool BookFilter(object item)
        {
            if (item is not Book b) return false;

            if (string.IsNullOrWhiteSpace(_bookQuery)) return true;

            return ContainsCI(b.Title, _bookQuery) || ContainsCI(b.ISBN, _bookQuery);
        }

        private bool VisitorFilter(object item)
        {
            if (item is not Visitor v) return false;

            // Nema upita => prikaži sve
            if (_visitorQueryParts.Count == 0) return true;

            // Pravilo: Jedna reč -> samo prezime (prezime sadrži reč)
            if (_visitorQueryParts.Count == 1)
                return ContainsCI(v.LastName, _visitorQueryParts[0]);

            // Pravilo: Dve reči -> prezime sadrži prvu, ime sadrži drugu
            if (_visitorQueryParts.Count == 2)
                return ContainsCI(v.LastName, _visitorQueryParts[0]) &&
                       ContainsCI(v.FirstName, _visitorQueryParts[1]);

            // Pravilo: Tri reči -> 1. broj karte, 2. ime, 3. prezime
            return ContainsCI(v.MembershipNumberCard, _visitorQueryParts[0]) &&
                   ContainsCI(v.FirstName, _visitorQueryParts[1]) &&
                   ContainsCI(v.LastName, _visitorQueryParts[2]);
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
    }
}
