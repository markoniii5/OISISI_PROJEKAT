using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;

namespace SajamKnjiga.GUI.Localization
{
    public sealed class TranslationSource : INotifyPropertyChanged
    {
        public static TranslationSource Instance { get; } =
            new TranslationSource();

        private readonly ResourceManager _resourceManager =
            Properties.Resources.ResourceManager;

        private CultureInfo _currentCulture =
            new CultureInfo("sr-RS");

        public string this[string key]
        {
            get
            {
                string? value =
                    _resourceManager.GetString(key, _currentCulture);

                return value ?? $"!{key}!";
            }
        }

        public CultureInfo CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (Equals(_currentCulture, value))
                    return;

                _currentCulture = value;
                CultureInfo.DefaultThreadCurrentCulture = value;
                CultureInfo.DefaultThreadCurrentUICulture = value;

                PropertyChanged?.Invoke(
                    this,
                    new PropertyChangedEventArgs(string.Empty));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public sealed class LocExtension : Binding
    {
        public LocExtension(string key)
            : base($"[{key}]")
        {
            Mode = BindingMode.OneWay;
            Source = TranslationSource.Instance;
        }
    }
}
