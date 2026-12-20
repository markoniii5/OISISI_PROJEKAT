using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.Views
{
    public partial class AdresaWindow : Window
    {
        public Adresa? NovaAdresa { get; private set; }

        public AdresaWindow()
        {
            InitializeComponent();
        }

        private void Polje_TextChanged(object sender, TextChangedEventArgs e)
        {
            PotvrdiDugme.IsEnabled =
                !string.IsNullOrWhiteSpace(UlicaTextBox.Text) &&
                !string.IsNullOrWhiteSpace(BrojTextBox.Text) &&
                !string.IsNullOrWhiteSpace(GradTextBox.Text) &&
                !string.IsNullOrWhiteSpace(DrzavaTextBox.Text);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!PotvrdiDugme.IsEnabled)
                return;

            NovaAdresa = new Adresa(
                UlicaTextBox.Text.Trim(),
                BrojTextBox.Text.Trim(),
                GradTextBox.Text.Trim(),
                DrzavaTextBox.Text.Trim());

            DialogResult = true;
            Close();
        }
    }
}

