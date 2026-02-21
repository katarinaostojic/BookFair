using BookFair.Core.Controllers;
using BookFair.Core.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookFair.WPF.Views
{
    public partial class PublisherBooksWindow : Window
    {
        private readonly BookController _bookController;
        private readonly Publisher _publisher;

        public ObservableCollection<Book> Books { get; } = new();

        public PublisherBooksWindow(BookController bookController, Publisher publisher)
        {
            InitializeComponent();

            _bookController = bookController;
            _publisher = publisher;

            PublisherInfoText.Text = $"Izdavač: {_publisher.PublisherName}";

            foreach (var b in _bookController.GetBooksByPublisher(_publisher.Id))
                Books.Add(b);

            DataContext = this;
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}