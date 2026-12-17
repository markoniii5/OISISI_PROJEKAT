using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Serialization;

namespace SajamKnjiga.GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AutorDAO _autorDAO = new AutorDAO();
        private readonly KnjigaDAO _knjigaDAO = new KnjigaDAO();

        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 3 / 4;
            Height = SystemParameters.PrimaryScreenHeight * 3 / 4;

            OsvjeziTabeluAutora();
            OsvjeziTabeluKnjiga();
        }

        private void Novi_Click(object sender, RoutedEventArgs e)
        {
            string aktivanTab = NazivAktivnogTaba();

            if (aktivanTab.Equals("Autori", StringComparison.OrdinalIgnoreCase))
            {
                var dialog = new AutorWindow
                {
                    Owner = this
                };

                if (dialog.ShowDialog() == true)
                {
                    Autor noviAutor = new Autor(
                        ime: dialog.ImeUnos,
                        prezime: dialog.PrezimeUnos,
                        datumRodjenja: dialog.DatumRodjenjaUnos ?? DateTime.Now,
                        adresaId: dialog.AdresaIdUnos,
                        telefon: dialog.TelefonUnos,
                        email: dialog.EmailUnos,
                        brojLicneKarte: dialog.LicnaKartaUnos,
                        godineIskustva: dialog.GodineIskustvaUnos
                    );

                    _autorDAO.AddAutor(noviAutor);
                    OsvjeziTabeluAutora();

                    MessageBox.Show(
                        $"Autor je uspješno dodat (ID: {noviAutor.Id}).",
                        "Novi autor",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                var dialog = new KnjigaWindow
                {
                    Owner = this
                };

                if (dialog.ShowDialog() == true)
                {
                    Knjiga novaKnjiga = new Knjiga(
                        isbn: dialog.IsbnUnos,
                        naziv: dialog.NazivUnos,
                        zanr: dialog.ZanrUnos,
                        godinaIzdanja: dialog.GodinaIzdanjaUnos,
                        cena: dialog.CijenaUnos,
                        brojStrana: dialog.BrojStranaUnos,
                        izdavacId: dialog.IzdavacIdUnos
                    );

                    _knjigaDAO.AddKnjiga(novaKnjiga);
                    OsvjeziTabeluKnjiga();

                    MessageBox.Show(
                        $"Knjiga je uspješno dodata (ID: {novaKnjiga.Id}).",
                        "Nova knjiga",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show(
                    $"Dodavanje novog entiteta za tab '{aktivanTab}'.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void Izmjeni_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Izmjena entiteta: {NazivAktivnogTaba()}");
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Brisanje entiteta: {NazivAktivnogTaba()}");
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Pretraga \" {PoljePretrage.Text} \" - tab: {NazivAktivnogTaba()}");
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.N)
            {
                Novi_Click(sender, e);
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.E)
            {
                Izmjeni_Click(sender, e);
            }
            else if (e.Key == Key.Delete)
            {
                Obrisi_Click(sender, e);
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.F)
            {
                Pretrazi_Click(sender, e);
            }
        }

        private string NazivAktivnogTaba()
        {
            if (Tabovi.SelectedItem is TabItem tab)
            {
                return tab.Header.ToString() ?? string.Empty;
            }
            return string.Empty;
        }

        private void OsvjeziTabeluAutora()
        {
            TabelaAutora.ItemsSource = null;
            TabelaAutora.ItemsSource = _autorDAO.GetAllAutori();
        }

        private void OsvjeziTabeluKnjiga()
        {
            TabelaKnjiga.ItemsSource = null;
            TabelaKnjiga.ItemsSource = _knjigaDAO.GetAllKnjige();
        }
    }
}