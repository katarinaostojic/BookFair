// BookFair.WPF/Localization/TranslationSource.cs
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;

namespace BookFair.WPF.Localization
{
    public class TranslationSource : INotifyPropertyChanged
    {
        private static readonly TranslationSource instance = new TranslationSource();
        public static TranslationSource Instance => instance;

        private readonly ResourceManager resourceManager = Properties.Resources.ResourceManager;
        private CultureInfo currentCulture = CultureInfo.CurrentCulture;

        public string this[string key] => resourceManager.GetString(key, currentCulture) ?? $"!{key}!";

        public CultureInfo CurrentCulture
        {
            get => currentCulture;
            set
            {
                if (!Equals(currentCulture, value))
                {
                    currentCulture = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class LocExtension : Binding
    {
        public LocExtension(string key) : base("[" + key + "]")
        {
            Mode = BindingMode.OneWay;
            Source = TranslationSource.Instance;
        }
    }
}