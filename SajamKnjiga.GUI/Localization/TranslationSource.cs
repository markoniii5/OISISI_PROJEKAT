using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows.Data;
using System.Windows.Markup;

namespace SajamKnjiga.GUI.Localization
{
    public sealed class TranslationSource : INotifyPropertyChanged
    {
        public static TranslationSource Instance { get; } = new();

        private readonly ResourceManager _resourceManager =
            Properties.Resources.ResourceManager;

        private CultureInfo _currentCulture = new("sr-RS");

        public string this[string key]
        {
            get
            {
                string? value = _resourceManager.GetString(key, _currentCulture);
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

    [MarkupExtensionReturnType(typeof(string))]
    public sealed class LocExtension : MarkupExtension
    {
        public string Key { get; set; } = string.Empty;

        public LocExtension()
        {
        }

        public LocExtension(string key)
        {
            Key = key;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return new Binding($"[{Key}]")
            {
                Source = TranslationSource.Instance,
                Mode = BindingMode.OneWay
            };
        }
    }
}
