using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookFair.Core.Models;

namespace BookFair.WPF.DTO
{
    public class AuthorSelectDTO : INotifyPropertyChanged
    {
        public Author Author { get; }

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

        public AuthorSelectDTO(Author author, bool selected = false)
        {
            Author = author;
            isSelected = selected;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
