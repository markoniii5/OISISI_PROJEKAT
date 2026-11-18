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
        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 3 / 4;
            Height = SystemParameters.PrimaryScreenHeight * 3 / 4;
        }

        private void Novi_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Novi entitet: {NazivAktivnogTaba()}");
        }

        private void Izmjeni_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Izmejna entitea: {NazivAktivnogTaba()}");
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
    }
}