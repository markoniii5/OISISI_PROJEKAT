using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SajamKnjiga.GUI.Views
{
    /// <summary>
    /// Interaction logic for AutorWindow.xaml
    /// </summary>
    public partial class AutorWindow : Window
    {
        public string ImeUnos { get; private set; } = string.Empty;
        public string PrezimeUnos { get; private set; } = string.Empty;
        public DateTime? DatumRodjenjaUnos { get; private set; }
        public int AdresaIdUnos { get; private set; } = 0;
        public string TelefonUnos { get; private set; } = string.Empty;
        public string EmailUnos { get; private set; } = string.Empty;
        public string LicnaKartaUnos { get; private set; } = string.Empty;
        public int GodineIskustvaUnos { get; private set; } = 0;
        public AutorWindow()
        {
            InitializeComponent();
        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ImeBox.Text) ||
                string.IsNullOrWhiteSpace(PrezimeBox.Text) ||
                string.IsNullOrWhiteSpace(LicnaKartaBox.Text))
            {
                MessageBox.Show(
                    "Popuni obavezna polja: Ime, Prezime i Broj lične karte.",
                    "Greška pri unosu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            ImeUnos = ImeBox.Text.Trim();
            PrezimeUnos = PrezimeBox.Text.Trim();
            LicnaKartaUnos = LicnaKartaBox.Text.Trim();
            DatumRodjenjaUnos = DatumRodjenjaPicker.SelectedDate;
            EmailUnos = EmailBox.Text.Trim();

            DialogResult = true;
        }
    }
}
