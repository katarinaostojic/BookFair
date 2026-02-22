using BookFair.Core.Controllers;
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.WPF.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookFair.WPF.Views
{
    public partial class EditVisitorWindow : Window, INotifyPropertyChanged
    {
        public VisitorDTO Visitor { get; set; }

        // Kupljene
        public ObservableCollection<PurchaseRowDTO> PurchasedRows { get; } = new();

        private PurchaseRowDTO _selectedPurchaseRow;
        public PurchaseRowDTO SelectedPurchaseRow
        {
            get => _selectedPurchaseRow;
            set
            {
                if (_selectedPurchaseRow != value)
                {
                    _selectedPurchaseRow = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _averageRatingText = "Prosečna ocena: 0";
        public string AverageRatingText
        {
            get => _averageRatingText;
            set
            {
                if (_averageRatingText != value)
                {
                    _averageRatingText = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _totalSpentText = "Potrošeno: 0 RSD";
        public string TotalSpentText
        {
            get => _totalSpentText;
            set
            {
                if (_totalSpentText != value)
                {
                    _totalSpentText = value;
                    OnPropertyChanged();
                }
            }
        }

        // Želje
        public ObservableCollection<WishlistBookRowDTO> WishlistRows { get; } = new();

        private WishlistBookRowDTO _selectedWishlistRow;
        public WishlistBookRowDTO SelectedWishlistRow
        {
            get => _selectedWishlistRow;
            set
            {
                if (_selectedWishlistRow != value)
                {
                    _selectedWishlistRow = value;
                    OnPropertyChanged();
                }
            }
        }

        private readonly VisitorController _visitorController;
        private readonly BookController _bookController;
        private readonly VisitorBookDAO _visitorBookDAO;
        private readonly int _visitorId;
        private readonly int _addressId;

        public EditVisitorWindow(
            VisitorController visitorController,
            BookController bookController,
            VisitorBookDAO visitorBookDAO,
            Visitor selectedVisitor)
        {
            InitializeComponent();
            DataContext = this;

            _visitorController = visitorController;
            _bookController = bookController;
            _visitorBookDAO = visitorBookDAO;

            _visitorId = selectedVisitor.Id;
            _addressId = selectedVisitor.AddressId;

            Visitor = new VisitorDTO(selectedVisitor);

            ReloadWishlist();
            ReloadPurchases();
        }

        private void ReloadWishlist()
        {
            WishlistRows.Clear();

            var books = _visitorController.GetWishlistBooks(_visitorId);
            foreach (var book in books)
                WishlistRows.Add(new WishlistBookRowDTO(book));
        }

        private void ReloadPurchases()
        {
            PurchasedRows.Clear();

            var purchases = _visitorController.GetPurchasesForVisitor(_visitorId);
            foreach (var p in purchases)
                PurchasedRows.Add(new PurchaseRowDTO(p));

            if (purchases.Count == 0)
            {
                AverageRatingText = "Prosečna ocena: 0";
                TotalSpentText = "Potrošeno: 0 RSD";
                return;
            }

            var avg = purchases.Average(p => p.Rating);
            var spent = purchases.Sum(p => p.PurchasedBook?.Price ?? 0);

            AverageRatingText = $"Prosečna ocena: {avg:0.0}";
            TotalSpentText = $"Potrošeno: {spent:0} RSD";
        }

        private void RemoveWishButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedWishlistRow == null)
            {
                MessageBox.Show("Izaberite knjigu sa liste želja.");
                return;
            }

            var confirm = new ConfirmRemoveWishlistWindow { Owner = this };
            if (confirm.ShowDialog() == true)
            {
                _visitorController.RemoveBookFromWishlist(_visitorId, SelectedWishlistRow.BookId);
                ReloadWishlist();
            }
        }

        private void PurchaseButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedWishlistRow == null)
            {
                MessageBox.Show("Izaberite knjigu sa liste želja.");
                return;
            }

            var window = new AddPurchaseWindow(SelectedWishlistRow.ISBN, SelectedWishlistRow.Naziv)
            {
                Owner = this
            };

            if (window.ShowDialog() == true)
            {
                var dateOnly = DateOnly.FromDateTime(window.PurchaseDate!.Value);

                _visitorController.AddPurchaseFromWishlist(
                    _visitorId,
                    SelectedWishlistRow.BookId,
                    dateOnly,
                    window.Rating!.Value);

                ReloadWishlist();
                ReloadPurchases();
            }
        }

        private void UndoPurchaseButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPurchaseRow == null)
            {
                MessageBox.Show("Molimo selektujte kupovinu koju želite da poništite.");
                return;
            }

            var confirm = new ConfirmRemovePurchaseWindow { Owner = this };

            if (confirm.ShowDialog() == true)
            {
                try
                {
                    _visitorController.DeletePurchase(SelectedPurchaseRow.PurchaseId);
                    _visitorController.AddBookToWishlist(_visitorId, SelectedPurchaseRow.BookId);

                    ReloadPurchases();
                    ReloadWishlist();

                    //MessageBox.Show("Uspešno poništeno!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška: {ex.Message}");
                }
            }
        }

        private void AddWishButton_Click(object sender, RoutedEventArgs e)
        {
            // 1) kupljene knjige
            var purchasedIds = _visitorController.GetPurchasesForVisitor(_visitorId)
                                                 .Select(p => p.BookId)
                                                 .ToList();

            // 2) već u listi želja
            var wishlistIds = _visitorBookDAO.GetBookIdsByVisitorId(_visitorId);

            // 3) sve knjige
            var allBooks = _bookController.GetAllBooks();

            // 4) filtriranje: pokaži samo one koje nisu ni kupljene ni već u wishlist
            var filteredBooks = allBooks
                .Where(b => !purchasedIds.Contains(b.Id) && !wishlistIds.Contains(b.Id))
                .Select(b => new BookSelectDTO(b))
                .ToList();

            AvailableBooksDataGrid.ItemsSource = filteredBooks;
            BookSelectionPanel.Visibility = Visibility.Visible;
        }

        private void ConfirmSelection_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableBooksDataGrid.ItemsSource is not List<BookSelectDTO> dtos)
                return;

            var selectedBooks = dtos.Where(x => x.IsSelected)
                                    .Select(x => x.Book)
                                    .ToList();

            if (selectedBooks.Count == 0)
            {
                MessageBox.Show("Niste izabrali nijednu knjigu.");
                return;
            }

            foreach (var book in selectedBooks)
            {
                _visitorController.AddBookToWishlist(_visitorId, book.Id);
            }

            BookSelectionPanel.Visibility = Visibility.Collapsed;
            ReloadWishlist();

            MessageBox.Show("Knjige su uspešno dodate u listu želja!");
        }

        private void CancelSelection_Click(object sender, RoutedEventArgs e)
        {
            BookSelectionPanel.Visibility = Visibility.Collapsed;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Visitor.IsValid)
            {
                MessageBox.Show("Posetilac ne može biti izmenjen. Nisu sva polja validno popunjena.");
                return;
            }

            try
            {
                var updatedAddress = Visitor.ToAddress();
                updatedAddress.Id = _addressId;

                var updatedVisitor = Visitor.ToVisitor(_addressId);
                updatedVisitor.Id = _visitorId;
                updatedVisitor.AddressId = _addressId;

                _visitorController.UpdateVisitor(updatedVisitor, updatedAddress);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}