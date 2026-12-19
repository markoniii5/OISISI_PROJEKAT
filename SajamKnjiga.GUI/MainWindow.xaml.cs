using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.Views;
using System.Collections.ObjectModel;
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
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<AutorDTO> Autori { get; set; }
        public AutorDTO? SelectedAutor { get; set; }

        public ObservableCollection<KnjigaDTO> Knjige { get; set; }
        public KnjigaDTO? SelectedKnjiga { get; set; }

        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            Autori = new ObservableCollection<AutorDTO>();
            Knjige = new ObservableCollection<KnjigaDTO>();

            _autorController = new AutorController();
            _knjigaController = new KnjigaController();

            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);

            Update();
        }

        public void Update()
        {
            Autori.Clear();
            foreach (Autor autor in _autorController.GetAllAutori())
            {
                Autori.Add(new AutorDTO(autor));
            }

            Knjige.Clear();
            foreach (Knjiga knjiga in _knjigaController.GetAllKnjige())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }
        }

        private string NazivAktivnogTaba()
        {
            if (Tabovi.SelectedItem is TabItem tab)
            {
                return tab.Header?.ToString() ?? string.Empty;
            }
            return string.Empty;
        }

        private void Novi_Click(object sender, RoutedEventArgs e)
        {
            string aktivanTab = NazivAktivnogTaba();

            if (aktivanTab.Equals("Autori", StringComparison.OrdinalIgnoreCase))
            {
                var dialog = new AutorWindow
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    _autorController.Add(dialog.AutorDto.ToAutor());
                }
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                var dialog = new KnjigaWindow
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    _knjigaController.Add(dialog.KnjigaDto.ToKnjiga());
                }
            }
        }

        private void Izmjeni_Click(object sender, RoutedEventArgs e)
        {
            string aktivanTab = NazivAktivnogTaba();

            if (aktivanTab.Equals("Autori", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show("Izaberi autora iz tabele za izmjenu.", "Obavještenje",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var dialog = new AutorWindow(SelectedAutor)
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    _autorController.Update(dialog.AutorDto.ToAutor());
                }
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show("Izaberi knjigu iz tabele za izmjenu.", "Obavještenje",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var dialog = new KnjigaWindow(SelectedKnjiga)
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    _knjigaController.Update(dialog.KnjigaDto.ToKnjiga());
                }
            }
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            string aktivanTab = NazivAktivnogTaba();

            if (aktivanTab.Equals("Autori", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedAutor == null)
                {
                    MessageBox.Show(
                        "Izaberi autora iz tabele za brisanje.",
                        "Obavještenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult potvrda = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete autora \"{SelectedAutor.Ime} {SelectedAutor.Prezime}\"?",
                    "Potvrda brisanja",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (potvrda != MessageBoxResult.Yes)
                    return;

                if (_autorController.HasRelatedBooks(SelectedAutor.Id))
                {
                    MessageBox.Show(
                        "Nije moguće obrisati autora jer postoje knjige povezane sa njim.",
                        "Referencijalna zavisnost",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                _autorController.Delete(SelectedAutor.Id);
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show(
                        "Izaberi knjigu iz tabele za brisanje.",
                        "Obavještenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult potvrda = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete knjigu \"{SelectedKnjiga.Naziv}\"?",
                    "Potvrda brisanja",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (potvrda != MessageBoxResult.Yes)
                    return;

                if (_knjigaController.HasDependencies(SelectedKnjiga.Id))
                {
                    MessageBox.Show(
                        "Nije moguće obrisati knjigu jer je povezana sa autorom, kupovinom ili listom želja.",
                        "Referencijalna zavisnost",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                _knjigaController.Delete(SelectedKnjiga.Id);
            }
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

    }
}