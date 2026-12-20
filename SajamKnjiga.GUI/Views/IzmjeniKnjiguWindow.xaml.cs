using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Localization;

namespace SajamKnjiga.GUI.Views
{
    public partial class IzmeniKnjiguWindow : Window, INotifyPropertyChanged
    {
        private readonly List<Autor> _sviAutori;

        public Knjiga Knjiga { get; }
        public Autor? IzabraniAutor { get; private set; }
        public bool AutorPromijenjen { get; private set; }

        public string Isbn { get; set; }
        public string Naziv { get; set; }
        public string CenaText { get; set; }
        public string GodinaText { get; set; }
        public string Zanr { get; set; }

        public string AutorPrikaz => IzabraniAutor == null
            ? string.Empty
            : $"{IzabraniAutor.Ime} {IzabraniAutor.Prezime}".Trim();

        public bool MozeDodatiAutora => IzabraniAutor == null;
        public bool MozeUklonitiAutora => IzabraniAutor != null;

        public IzmeniKnjiguWindow(Knjiga knjiga, IEnumerable<Autor> sviAutori, Autor? trenutniAutor)
        {
            InitializeComponent();

            Knjiga = knjiga;
            _sviAutori = sviAutori.ToList();
            IzabraniAutor = trenutniAutor;

            Isbn = knjiga.Isbn ?? string.Empty;
            Naziv = knjiga.Naziv ?? string.Empty;
            CenaText = knjiga.Cena.ToString("0.00", CultureInfo.CurrentCulture);
            GodinaText = knjiga.GodinaIzdanja.ToString(CultureInfo.InvariantCulture);
            Zanr = knjiga.Zanr ?? string.Empty;

            DataContext = this;
        }

        private void OsveziAutorStanje()
        {
            OnPropertyChanged(nameof(AutorPrikaz));
            OnPropertyChanged(nameof(MozeDodatiAutora));
            OnPropertyChanged(nameof(MozeUklonitiAutora));
        }

        private void DodajAutora_Click(object sender, RoutedEventArgs e)
        {
            if (IzabraniAutor != null) return;

            var dialog = new OdaberiAutoraWindow(_sviAutori)
            {
                Owner = this
            };

            if (dialog.ShowDialog() == true && dialog.SelektovaniAutor != null)
            {
                IzabraniAutor = dialog.SelektovaniAutor;
                AutorPromijenjen = true;
                OsveziAutorStanje();
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Isbn) ||
                string.IsNullOrWhiteSpace(Naziv) ||
                string.IsNullOrWhiteSpace(Zanr))
            {
                MessageBox.Show(
                    TranslationSource.Instance["MsgRequiredFields"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(CenaText, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal cena) &&
                !decimal.TryParse(CenaText, NumberStyles.Any, CultureInfo.InvariantCulture, out cena))
            {
                MessageBox.Show(
                    TranslationSource.Instance["MsgInvalidPrice"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Knjiga.Cena = cena;

            if (!int.TryParse(GodinaText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int godina))
            {
                MessageBox.Show(
                    TranslationSource.Instance["MsgInvalidYear"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Knjiga.Isbn = Isbn.Trim();
            Knjiga.Naziv = Naziv.Trim();
            Knjiga.Cena = cena;
            Knjiga.GodinaIzdanja = godina;
            Knjiga.Zanr = Zanr.Trim();

            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


        private void UkloniAutora_Click(object sender, RoutedEventArgs e)
        {
            if (IzabraniAutor == null) return;

            var potvrda = new PotvrdaWindow(
                TranslationSource.Instance["RemoveAuthorTitle"],
                TranslationSource.Instance["MsgConfirmRemoveAuthor"])
            {
                Owner = this
            };

            if (potvrda.ShowDialog() == true)
            {
                IzabraniAutor = null;
                AutorPromijenjen = true;
                OsveziAutorStanje();
            }
        }
    }

}