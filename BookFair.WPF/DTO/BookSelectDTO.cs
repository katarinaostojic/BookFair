using BookFair.Core.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookFair.WPF.DTO
{
    public class BookSelectDTO : INotifyPropertyChanged
    {
        public Book Book { get; set; }
        private bool isSelected;

        public bool IsSelected
        {
            get => isSelected;
            set
            {
                if (value != isSelected)
                {
                    isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public BookSelectDTO(Book book, bool selected = false)
        {
            Book = book;
            isSelected = selected;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}