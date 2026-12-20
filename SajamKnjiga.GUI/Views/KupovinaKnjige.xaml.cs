using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.Views
{
    public partial class KupovinaKnjigeWindow : Window, INotifyPropertyChanged
    {
        public string Isbn { get; }
        public string NazivKnjige { get; }

        private string _ocenaText = string.Empty;
        public string OcenaText
        {
            get => _ocenaText;
            set
            {
                if (_ocenaText == value) return;
                _ocenaText = value;
                OnPropertyChanged();
                ProvjeriValidnost();
            }
        }

        private DateTime? _datumKupovine = DateTime.Today;
        public DateTime? DatumKupovine
        {
            get => _datumKupovine;
            set
            {
                if (_datumKupovine == value) return;
                _datumKupovine = value;
                OnPropertyChanged();
                ProvjeriValidnost();
            }
        }

        public int RezultatOcena { get; private set; }
        public DateTime RezultatDatumKupovine { get; private set; }

        public KupovinaKnjigeWindow(Knjiga knjiga)
        {
            InitializeComponent();

            Isbn = knjiga.Isbn ?? string.Empty;
            NazivKnjige = knjiga.Naziv ?? string.Empty;

            DataContext = this;
            ProvjeriValidnost();
        }

        private void ProvjeriValidnost()
        {
            if (PotvrdiDugme == null)
                return;

            bool ocenaValidna =
                int.TryParse(OcenaText?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int ocena)
                && ocena >= 1 && ocena <= 5;

            bool datumValidan = DatumKupovine.HasValue && DatumKupovine.Value != default;

            PotvrdiDugme.IsEnabled = ocenaValidna && datumValidan;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!PotvrdiDugme.IsEnabled || !DatumKupovine.HasValue)
                return;

            RezultatOcena = int.Parse(OcenaText.Trim(), CultureInfo.InvariantCulture);
            RezultatDatumKupovine = DatumKupovine.Value.Date;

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
    }
}