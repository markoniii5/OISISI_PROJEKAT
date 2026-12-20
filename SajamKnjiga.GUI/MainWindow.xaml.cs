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
using System.Windows.Threading;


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
        public ObservableCollection<PosjetilacDTO> Posjetioci { get; set; }
        public PosjetilacDTO? SelectedPosjetilac { get; set; }

        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;
        private readonly PosjetilacController _posjetilacController;
        private readonly DispatcherTimer _statusTimer;


        public MainWindow()
        {
            InitializeComponent();

            _statusTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _statusTimer.Tick += (_, _) => AzurirajSat();
            _statusTimer.Start();
            Closed += (_, _) => _statusTimer.Stop();

            AzurirajStatusBar();


            Autori = new ObservableCollection<AutorDTO>();
            Knjige = new ObservableCollection<KnjigaDTO>();
            Posjetioci = new ObservableCollection<PosjetilacDTO>();

            _autorController = new AutorController();
            _knjigaController = new KnjigaController();
            _posjetilacController = new PosjetilacController();

            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);
            _posjetilacController.Subscribe(this);

            DataContext = this;
            Update();
        }


        public void Update()
        {
            Posjetioci.Clear();

            var adrese = _posjetilacController.GetAllAdrese();

            foreach (Posjetilac posjetilac in _posjetilacController.GetAllPosjetioci())
            {
                PosjetilacDTO dto = new PosjetilacDTO(posjetilac);
                Adresa? adresa = adrese.Find(a => a.Id == posjetilac.AdresaId);

                dto.AdresaPrikaz = adresa?.ToString() ?? string.Empty;
                Posjetioci.Add(dto);
            }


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
            else if (aktivanTab.Equals("Posjetioci", StringComparison.OrdinalIgnoreCase))
            {
                var adrese = _posjetilacController.GetAllAdrese();

                if (adrese.Count == 0)
                {
                    MessageBox.Show(
                        "Nema unijetih adresa. Prvo dodaj adresu.",
                        "Obavještenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                var dialog = new PosjetilacWindow(_posjetilacController, adrese)

                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    Adresa? adresa = adrese.Find(
                        a => a.Id == dialog.PosjetilacDto.AdresaId);

                    if (adresa == null)
                    {
                        MessageBox.Show(
                            "Izabrana adresa nije pronađena.",
                            "Greška",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    _posjetilacController.Add(
                        dialog.PosjetilacDto.ToPosjetilac(adresa));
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
            else if (aktivanTab.Equals("Posjetioci", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedPosjetilac == null)
                {
                    MessageBox.Show(
                        "Izaberi posjetioca iz tabele za izmjenu.",
                        "Obavještenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                var adrese = _posjetilacController.GetAllAdrese();

                var dialog = new PosjetilacWindow(_posjetilacController, adrese, SelectedPosjetilac)

                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    Adresa? adresa = adrese.Find(
                        a => a.Id == dialog.PosjetilacDto.AdresaId);

                    if (adresa == null)
                    {
                        MessageBox.Show(
                            "Izabrana adresa nije pronađena.",
                            "Greška",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    _posjetilacController.Update(
                        dialog.PosjetilacDto.ToPosjetilac(adresa));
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
            else if (aktivanTab.Equals("Posjetioci", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedPosjetilac == null)
                {
                    MessageBox.Show(
                        "Izaberi posjetioca iz tabele za brisanje.",
                        "Obavještenje",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult potvrda = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete posjetioca " +
                    $"\"{SelectedPosjetilac.Ime} {SelectedPosjetilac.Prezime}\"?",
                    "Potvrda brisanja",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (potvrda != MessageBoxResult.Yes)
                    return;

                if (_posjetilacController.HasRelatedPurchases(SelectedPosjetilac.Id))
                {
                    MessageBox.Show(
                        "Nije moguće obrisati posjetioca jer ima evidentirane kupovine.",
                        "Referencijalna zavisnost",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                _posjetilacController.Delete(SelectedPosjetilac.Id);
            }

        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            string upit = PoljePretrage.Text;
            string aktivanTab = NazivAktivnogTaba();

            if (aktivanTab.Equals("Autori", StringComparison.OrdinalIgnoreCase))
            {
                Autori.Clear();
                foreach (Autor autor in _autorController.SearchAutori(upit))
                {
                    Autori.Add(new AutorDTO(autor));
                }
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                Knjige.Clear();
                foreach (Knjiga knjiga in _knjigaController.SearchKnjige(upit))
                {
                    Knjige.Add(new KnjigaDTO(knjiga));
                }
            }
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
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.S)
            {
                Sacuvaj_Click(sender, e);
            }
        }
        private void AzurirajSat()
        {
            DatumStatus.Text = DateTime.Now.ToString("dd.MM.yyyy");
            VrijemeStatus.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void AzurirajStatusBar()
        {
            AktivniTabStatus.Text = NazivAktivnogTaba();
            AzurirajSat();
        }

        private void Tabovi_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (e.OriginalSource == Tabovi)
                AzurirajStatusBar();
        }
        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            // DAO čuva promjene odmah nakon svake operacije.
            MessageBox.Show(
                "Podaci se automatski čuvaju nakon svake izmjene.",
                "Sajam knjiga",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void OtvoriPosjetioce_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 0;
        }

        private void OtvoriAutore_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 1;
        }

        private void OtvoriKnjige_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 2;
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OProgramu_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Informacioni sistem uprave sajma knjiga.\n" +
                "Verzija 1.0\n" +
                "Članovi tima: Marko Nikolić i Nikola Marčeta.",
                "O programu",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }


    }

}