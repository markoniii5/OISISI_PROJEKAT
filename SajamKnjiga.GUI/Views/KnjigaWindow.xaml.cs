using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for Knjiga.xaml
    /// </summary>
    public partial class KnjigaWindow : Window
    {
        public string IsbnUnos { get; private set; } = string.Empty;
        public string NazivUnos { get; private set; } = string.Empty;
        public decimal CijenaUnos { get; private set; }
        public int GodinaIzdanjaUnos { get; private set; }
        public string ZanrUnos { get; private set; } = string.Empty;
        public int BrojStranaUnos { get; private set; }
        public int IzdavacIdUnos { get; private set; }
        public KnjigaWindow()
        {
            InitializeComponent();
        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IsbnBox.Text) || string.IsNullOrWhiteSpace(NazivBox.Text))
            {
                MessageBox.Show(
                    "Popuni obavezna polja: ISBN i Naziv.",
                    "Greška pri unosu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string cijenaTekst = CijenaBox.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(cijenaTekst, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cijena) || cijena < 0)
            {
                MessageBox.Show(
                    "Unesi ispravnu cijeenu (nenegativan broj).",
                    "Greška pri unosu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(GodinaBox.Text.Trim(), out int godina) || godina <= 0)
            {
                MessageBox.Show(
                    "Unesi ispravnu godinu izdanja.",
                    "Greška pri unosu",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            IsbnUnos = IsbnBox.Text.Trim();
            NazivUnos = NazivBox.Text.Trim();
            CijenaUnos = cijena;
            GodinaIzdanjaUnos = godina;
            ZanrUnos = ZanrBox.Text.Trim();

            DialogResult = true;
        }
    }
}
