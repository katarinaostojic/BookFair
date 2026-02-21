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

        private List<string> _authorQueryParts = new();
        private string _bookQuery = string.Empty;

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

            Visitors.Clear();
            foreach (var v in AppData.VisitorController.GetAllVisitors())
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

                var win = new EditAuthorWindow(AppData.AuthorController, SelectedAuthor);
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
