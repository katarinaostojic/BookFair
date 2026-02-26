using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WPF.DTO;
using BookFair.WPF.Localization;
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

        public ObservableCollection<PurchaseRowDTO> PurchasedRows { get; } = new();

        private PurchaseRowDTO _selectedPurchaseRow;
        public PurchaseRowDTO SelectedPurchaseRow
        {
            get => _selectedPurchaseRow;
            set { if (_selectedPurchaseRow != value) { _selectedPurchaseRow = value; OnPropertyChanged(); } }
        }

        private string _averageRatingText;
        public string AverageRatingText
        {
            get => _averageRatingText;
            set { if (_averageRatingText != value) { _averageRatingText = value; OnPropertyChanged(); } }
        }

        private string _totalSpentText;
        public string TotalSpentText
        {
            get => _totalSpentText;
            set { if (_totalSpentText != value) { _totalSpentText = value; OnPropertyChanged(); } }
        }

        public ObservableCollection<WishlistBookRowDTO> WishlistRows { get; } = new();

        private WishlistBookRowDTO _selectedWishlistRow;
        public WishlistBookRowDTO SelectedWishlistRow
        {
            get => _selectedWishlistRow;
            set { if (_selectedWishlistRow != value) { _selectedWishlistRow = value; OnPropertyChanged(); } }
        }

        private readonly VisitorController _visitorController;
        private readonly BookController _bookController;
        private readonly int _visitorId;
        private readonly int _addressId;

        private string T(string key) => TranslationSource.Instance[key];
        private string L(string msgOrKey)
        {
            var t = T(msgOrKey);
            return t == $"!{msgOrKey}!" ? msgOrKey : t;
        }

        public EditVisitorWindow(
            VisitorController visitorController,
            BookController bookController,
            Visitor selectedVisitor)
        {
            InitializeComponent();
            DataContext = this;

            _visitorController = visitorController;
            _bookController = bookController;

            _visitorId = selectedVisitor.Id;
            _addressId = selectedVisitor.AddressId;

            Visitor = new VisitorDTO(selectedVisitor);
            Visitor.MembershipCardExists = (id, ck) =>
                _visitorController.GetAllVisitors().Any(v =>
                    v.Id != id &&
                    string.Equals((v.MembershipNumberCard ?? "").Trim(), (ck ?? "").Trim(), StringComparison.OrdinalIgnoreCase));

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
                AverageRatingText = string.Format(T("EditVisitor_AverageRating_Format"), "0");
                TotalSpentText = string.Format(T("EditVisitor_TotalSpent_Format"), "0");
                return;
            }

            var avg = purchases.Average(p => p.Rating);
            var spent = purchases.Sum(p => p.PurchasedBook?.Price ?? 0);

            AverageRatingText = string.Format(T("EditVisitor_AverageRating_Format"), avg.ToString("0.0"));
            TotalSpentText = string.Format(T("EditVisitor_TotalSpent_Format"), spent.ToString("0"));
        }

        private void RemoveWishButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedWishlistRow == null)
            {
                MessageBox.Show(T("Msg_SelectWishlistBook"));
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
                MessageBox.Show(T("Msg_SelectWishlistBook"));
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
                MessageBox.Show(T("Msg_SelectPurchaseToUndo"));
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
                }
                catch (Exception ex)
                {
                    MessageBox.Show(string.Format(T("Msg_Error_Format"), L(ex.Message)));
                }
            }
        }

        private void AddWishButton_Click(object sender, RoutedEventArgs e)
        {
            var purchasedIds = _visitorController.GetPurchasesForVisitor(_visitorId)
                                                 .Select(p => p.BookId)
                                                 .ToList();

            var wishlistIds = _visitorController.GetWishlistBooks(_visitorId)
                                                .Select(b => b.Id)
                                                .ToList();

            var allBooks = _bookController.GetAllBooks();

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

            var selectedBooks = dtos.Where(x => x.IsSelected).Select(x => x.Book).ToList();

            if (selectedBooks.Count == 0)
            {
                MessageBox.Show(T("Msg_NoBookSelected"));
                return;
            }

            foreach (var book in selectedBooks)
                _visitorController.AddBookToWishlist(_visitorId, book.Id);

            BookSelectionPanel.Visibility = Visibility.Collapsed;
            ReloadWishlist();
            MessageBox.Show(T("Msg_WishlistBooksAdded"));
        }

        private void CancelSelection_Click(object sender, RoutedEventArgs e)
        {
            BookSelectionPanel.Visibility = Visibility.Collapsed;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Visitor.IsValid)
            {
                MessageBox.Show(T("Msg_EditVisitor_Invalid"));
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
                MessageBox.Show(string.Format(T("Msg_Error_Format"), L(ex.Message)));
            }
        }

        private void OdustaniButton_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}