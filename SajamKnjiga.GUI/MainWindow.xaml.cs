using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.Localization;
using SajamKnjiga.GUI.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using System.Windows.Threading;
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
        public ObservableCollection<PosjetilacDTO> Posjetioci { get; set; }
        public PosjetilacDTO? SelectedPosjetilac { get; set; }

        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;
        private readonly PosjetilacController _posjetilacController;
        private readonly DispatcherTimer _statusTimer;

        private const int VelicinaStranice = 16;

        private List<Autor> _filtriraniAutori = new();
        private string _autorSortKolona = "Prezime";
        private ListSortDirection _autorSortSmjer = ListSortDirection.Ascending;
        private int _autorStranica = 1;
        private bool _autorSortAktivno = false;
        private List<Knjiga> _filtriraneKnjige = new();
        private string _knjigaSortKolona = "Naziv";
        private ListSortDirection _knjigaSortSmjer = ListSortDirection.Ascending;
        private int _knjigaStranica = 1;
        private bool _knjigaSortAktivno = false;
        private int _autorUkupnoStrana = 1;
        private int _knjigaUkupnoStrana = 1;
        private const string SRB = "sr-RS";
        private const string ENG = "en-US";
        private readonly App _app;
        private static string Loc(string key) => TranslationSource.Instance[key];
        public ObservableCollection<IzdavacDTO> Izdavaci { get; set; }
        public IzdavacDTO? SelectedIzdavac { get; set; }
        private readonly AdresaDAO _adresaDao = new();
        private readonly IzdavacController _izdavacController;
        public MainWindow()
        {
            InitializeComponent();

            _app = (App)Application.Current;
            _app.ChangeLanguage(SRB);
            TranslationSource.Instance.PropertyChanged += (_, _) =>
            {
                AzurirajStatusBar();
                OsvjeziPrikaz();
            };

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
            Izdavaci = new ObservableCollection<IzdavacDTO>();
            
            
            _autorController = new AutorController();
            _knjigaController = new KnjigaController();
            _posjetilacController = new PosjetilacController();
            _izdavacController = new IzdavacController();

            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);
            _posjetilacController.Subscribe(this);
            _izdavacController.Subscribe(this);

            DataContext = this;
            Update();
        }


        public void Update()
        {
            _filtriraniAutori = _autorController.SearchAutori(PoljePretrage.Text).ToList();
            _filtriraneKnjige = _knjigaController.SearchKnjige(PoljePretrage.Text).ToList();

            _autorStranica = 1;
            _knjigaStranica = 1;

            OsvjeziPrikaz();

            Posjetioci.Clear();

            var adrese = _posjetilacController.GetAllAdrese();

            foreach (Posjetilac posjetilac in _posjetilacController.GetAllPosjetioci())
            {
                PosjetilacDTO dto = new PosjetilacDTO(posjetilac);
                Adresa? adresa = adrese.Find(a => a.Id == posjetilac.AdresaId);

                dto.AdresaPrikaz = adresa == null
                    ? string.Empty
                    : $"{adresa.Ulica} {adresa.Broj}, {adresa.Grad}, {adresa.Drzava}";
                Posjetioci.Add(dto);
            }

            Izdavaci.Clear();
            var sviAutori = _autorController.SearchAutori(string.Empty).ToList();
            foreach (var izdavac in _izdavacController.GetAllIzdavaci())
            {
                Izdavaci.Add(new IzdavacDTO(izdavac, sviAutori));
            }
        }

        private string NazivAktivnogTaba()
        {
            if (Tabovi.SelectedItem is TabItem tab && tab.Tag is string tag)
                return tag;

            return Tabovi.SelectedIndex switch
            {
                0 => "Posjetioci",
                1 => "Autori",
                2 => "Knjige",
                3 => "Izdavaci",
                _ => string.Empty
            };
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
                    _autorController.Add(dialog.AutorDto.ToAutor());
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                var dialog = new KnjigaWindow
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                    _knjigaController.Add(dialog.KnjigaDto.ToKnjiga());
            }
            else if (aktivanTab.Equals("Posjetioci", StringComparison.OrdinalIgnoreCase))
            {
                var dialog = new PosjetilacWindow(
                    _posjetilacController,
                    _posjetilacController.GetAllAdrese())
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    Adresa? adresa = _posjetilacController.GetAllAdrese()
                        .Find(a => a.Id == dialog.PosjetilacDto.AdresaId);

                    if (adresa == null)
                    {
                        MessageBox.Show(
                            Loc("MsgAddressNotFound"),
                            Loc("MsgErrorTitle"),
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
                    MessageBox.Show(Loc("MsgSelectAuthorEdit"), Loc("MsgInfoTitle"),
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
                    MessageBox.Show(Loc("MsgSelectBookEdit"), Loc("MsgInfoTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                IzmjeniKnjigu();
                return;
            }
            else if (aktivanTab.Equals("Posjetioci", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedPosjetilac == null)
                {
                    MessageBox.Show(Loc("MsgSelectVisitorEdit"), Loc("MsgInfoTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var autorKnjigaDao = new AutorKnjigaDAO();
                var autoriPoId = _autorController.SearchAutori(string.Empty)
                    .GroupBy(a => a.Id)
                    .ToDictionary(g => g.Key, g => g.First());

                var izdavaciPoId = _izdavacController.GetAllIzdavaci()
                    .GroupBy(i => i.Id)
                    .ToDictionary(g => g.Key, g => g.First());

                string ResolveAutori(int knjigaId)
                {
                    var imena = autorKnjigaDao.GetAllAutoreKnjige(knjigaId)
                        .Select(id => autoriPoId.TryGetValue(id, out var a)
                            ? $"{a.Ime} {a.Prezime}".Trim()
                            : null)
                        .Where(s => !string.IsNullOrWhiteSpace(s));

                    return string.Join(", ", imena);
                }

                var izdavacKnjigaDao = new IzdavacKnjigaDAO();
                var sviIzdavaci = _izdavacController.GetAllIzdavaci();

                string ResolveIzdavac(Knjiga knjiga)
                {
                    var izdavac = sviIzdavaci.FirstOrDefault(i =>
                        izdavacKnjigaDao.GetKnjigaIdsByIzdavac(i.Id).Contains(knjiga.Id));

                    if (izdavac != null)
                        return izdavac.Naziv;

                    return izdavaciPoId.TryGetValue(knjiga.IzdavacId, out var izd)
                        ? izd.Naziv
                        : string.Empty;
                }

                var dialog = new PosjetilacWindow(
                    _posjetilacController,
                    _posjetilacController.GetAllAdrese(),
                    SelectedPosjetilac,
                    _knjigaController.SearchKnjige(string.Empty),
                    ResolveAutori,
                    ResolveIzdavac)
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (dialog.ShowDialog() == true)
                {
                    Adresa? adresa = _posjetilacController.GetAllAdrese()
                                           .Find(a => a.Id == dialog.PosjetilacDto.AdresaId);
                    if (adresa == null)
                    {
                        MessageBox.Show(Loc("MsgAddressNotFound"), Loc("MsgErrorTitle"),
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    _posjetilacController.Update(dialog.PosjetilacDto.ToPosjetilac(adresa));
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
                    MessageBox.Show(Loc("MsgSelectAuthorDelete"), Loc("MsgInfoTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult potvrda = MessageBox.Show(
                    string.Format(Loc("MsgConfirmDeleteAuthor"), $"{SelectedAutor.Ime} {SelectedAutor.Prezime}"),
                    Loc("MsgConfirmDeleteTitle"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (potvrda != MessageBoxResult.Yes)
                    return;

                if (_autorController.HasRelatedBooks(SelectedAutor.Id))
                {
                    MessageBox.Show(Loc("MsgAuthorHasBooks"), Loc("MsgDependencyTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _autorController.Delete(SelectedAutor.Id);
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedKnjiga == null)
                {
                    MessageBox.Show(Loc("MsgSelectBookDelete"), Loc("MsgInfoTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult potvrda = MessageBox.Show(
                    string.Format(Loc("MsgConfirmDeleteBook"), SelectedKnjiga.Naziv),
                    Loc("MsgConfirmDeleteTitle"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (potvrda != MessageBoxResult.Yes)
                    return;

                if (_knjigaController.HasDependencies(SelectedKnjiga.Id))
                {
                    MessageBox.Show(Loc("MsgBookHasDependencies"), Loc("MsgDependencyTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _knjigaController.Delete(SelectedKnjiga.Id);
            }
            else if (aktivanTab.Equals("Posjetioci", StringComparison.OrdinalIgnoreCase))
            {
                if (SelectedPosjetilac == null)
                {
                    MessageBox.Show(Loc("MsgSelectVisitorDelete"), Loc("MsgInfoTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult potvrda = MessageBox.Show(
                    string.Format(Loc("MsgConfirmDeleteVisitor"), $"{SelectedPosjetilac.Ime} {SelectedPosjetilac.Prezime}"),
                    Loc("MsgConfirmDeleteTitle"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (potvrda != MessageBoxResult.Yes)
                    return;

                if (_posjetilacController.HasRelatedPurchases(SelectedPosjetilac.Id))
                {
                    MessageBox.Show(Loc("MsgVisitorHasPurchases"), Loc("MsgDependencyTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _posjetilacController.Delete(SelectedPosjetilac.Id);
            }
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            string aktivanTab = NazivAktivnogTaba();
            string upit = PoljePretrage.Text.Trim();

            if (aktivanTab.Equals("Posjetioci", StringComparison.OrdinalIgnoreCase))
            {
                string[] rijeci = upit.Split(
                    ',',
                    StringSplitOptions.TrimEntries |
                    StringSplitOptions.RemoveEmptyEntries);

                IEnumerable<Posjetilac> rezultat = _posjetilacController.GetAllPosjetioci();

                if (rijeci.Length == 1)
                {
                    rezultat = rezultat.Where(p =>
                        p.Prezime.Contains(rijeci[0], StringComparison.OrdinalIgnoreCase));
                }
                else if (rijeci.Length == 2)
                {
                    rezultat = rezultat.Where(p =>
                        p.Prezime.Contains(rijeci[0], StringComparison.OrdinalIgnoreCase) &&
                        p.Ime.Contains(rijeci[1], StringComparison.OrdinalIgnoreCase));
                }
                else if (rijeci.Length == 3)
                {
                    rezultat = rezultat.Where(p =>
                        p.BrojClanskeKarte.Contains(rijeci[0], StringComparison.OrdinalIgnoreCase) &&
                        p.Ime.Contains(rijeci[1], StringComparison.OrdinalIgnoreCase) &&
                        p.Prezime.Contains(rijeci[2], StringComparison.OrdinalIgnoreCase));
                }
                else if (rijeci.Length > 3)
                {
                    rezultat = Enumerable.Empty<Posjetilac>();
                }

                List<Adresa> adrese = _posjetilacController.GetAllAdrese();
                Posjetioci.Clear();

                foreach (Posjetilac posjetilac in rezultat)
                {
                    PosjetilacDTO dto = new PosjetilacDTO(posjetilac);
                    dto.AdresaPrikaz = adrese
                        .Find(a => a.Id == posjetilac.AdresaId)?.ToString()
                        ?? string.Empty;
                    Posjetioci.Add(dto);
                }

                return;
            }

            if (aktivanTab.Equals("Autori", StringComparison.OrdinalIgnoreCase))
            {
                _filtriraniAutori = _autorController.SearchAutori(upit).ToList();
                _autorStranica = 1;
            }
            else if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                _filtriraneKnjige = _knjigaController.SearchKnjige(upit).ToList();
                _knjigaStranica = 1;
            }

            OsvjeziPrikaz();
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
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.R)
            {
                JezikSrpski_Click(sender, e);
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.L)
            {
                JezikEngleski_Click(sender, e);
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D1)
            {
                OtvoriPosjetioce_Click(sender, e);
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D2)
            {
                OtvoriKnjige_Click(sender, e);
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D3)
            {
                OtvoriAutore_Click(sender, e);
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.D4)
            {
                OtvoriIzdavace_Click(sender, e);
            }

        }
        private void AzurirajSat()
        {
            DatumStatus.Text = DateTime.Now.ToString("dd.MM.yyyy");
            VrijemeStatus.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        private string NazivAktivnogTabaLokalizovan()
        {
            return Tabovi.SelectedIndex switch
            {
                0 => TranslationSource.Instance["TabVisitors"],
                1 => TranslationSource.Instance["TabAuthors"],
                2 => TranslationSource.Instance["TabBooks"],
                3 => TranslationSource.Instance["TabPublishers"],
                _ => string.Empty
            };
        }
        private void AzurirajStatusBar()
        {
            AktivniTabStatus.Text = NazivAktivnogTabaLokalizovan();
            AzurirajSat();
        }

        private void Tabovi_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (e.OriginalSource == Tabovi)
            {
                AzurirajStatusBar();
                OsvjeziPrikaz();
            }
        }
        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(Loc("MsgAutoSaveInfo"), Loc("AppTitle"),
                MessageBoxButton.OK, MessageBoxImage.Information);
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
                "Sajam knjiga — informacioni sistem za upravu sajma.\n\n" +
                "Marko Nikolić — student 1; radio je modele i funkcionalnosti " +
                "za posjetioce, kupovine i izdavače.\n\n" +
                "Nikola Marčeta — student 2; radio je modele i funkcionalnosti " +
                "za autore, knjige i adrese.",
                "O programu",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }


        private void TabelaAutora_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string? kolona = e.Column.SortMemberPath;
            if (string.IsNullOrEmpty(kolona)) return;

            if (_autorSortKolona == kolona)
                _autorSortSmjer = _autorSortSmjer == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            else
            {
                _autorSortKolona = kolona;
                _autorSortSmjer = ListSortDirection.Ascending;
            }

            e.Column.SortDirection = _autorSortSmjer;
            _autorSortAktivno = true;
            _autorStranica = 1;
            OsvjeziPrikaz();
        }

        private void TabelaKnjiga_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string? kolona = e.Column.SortMemberPath;
            if (string.IsNullOrEmpty(kolona)) return;

            if (_knjigaSortKolona == kolona)
                _knjigaSortSmjer = _knjigaSortSmjer == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            else
            {
                _knjigaSortKolona = kolona;
                _knjigaSortSmjer = ListSortDirection.Ascending;
            }

            e.Column.SortDirection = _knjigaSortSmjer;
            _knjigaSortAktivno = true;
            _knjigaStranica = 1;
            OsvjeziPrikaz();
        }

        private static IEnumerable<Autor> SortirajAutore(IEnumerable<Autor> izvor, string kolona, ListSortDirection smjer)
        {
            Func<Autor, string> keySelector = kolona switch
            {
                "Ime" => a => a.Ime ?? string.Empty,
                "Prezime" => a => a.Prezime ?? string.Empty,
                "Email" => a => a.Email ?? string.Empty,
                _ => a => a.Prezime ?? string.Empty
            };

            return smjer == ListSortDirection.Ascending
                ? izvor.OrderBy(keySelector, StringComparer.CurrentCultureIgnoreCase)
                : izvor.OrderByDescending(keySelector, StringComparer.CurrentCultureIgnoreCase);
        }

        private static IEnumerable<Knjiga> SortirajKnjige(IEnumerable<Knjiga> izvor, string kolona, ListSortDirection smjer)
        {
            return (kolona, smjer) switch
            {
                ("Isbn", ListSortDirection.Ascending) => izvor.OrderBy(k => k.Isbn, StringComparer.OrdinalIgnoreCase),
                ("Isbn", ListSortDirection.Descending) => izvor.OrderByDescending(k => k.Isbn, StringComparer.OrdinalIgnoreCase),

                ("Naziv", ListSortDirection.Ascending) => izvor.OrderBy(k => k.Naziv, StringComparer.CurrentCultureIgnoreCase),
                ("Naziv", ListSortDirection.Descending) => izvor.OrderByDescending(k => k.Naziv, StringComparer.CurrentCultureIgnoreCase),

                ("Zanr", ListSortDirection.Ascending) => izvor.OrderBy(k => k.Zanr, StringComparer.CurrentCultureIgnoreCase),
                ("Zanr", ListSortDirection.Descending) => izvor.OrderByDescending(k => k.Zanr, StringComparer.CurrentCultureIgnoreCase),

                ("Cena", ListSortDirection.Ascending) => izvor.OrderBy(k => k.Cena),
                ("Cena", ListSortDirection.Descending) => izvor.OrderByDescending(k => k.Cena),

                ("GodinaIzdanja", ListSortDirection.Ascending) => izvor.OrderBy(k => k.GodinaIzdanja),
                ("GodinaIzdanja", ListSortDirection.Descending) => izvor.OrderByDescending(k => k.GodinaIzdanja),

                _ => izvor.OrderBy(k => k.Naziv, StringComparer.CurrentCultureIgnoreCase)
            };
        }

        private void OsvjeziPrikaz()
        {
            // Autori
            var sortiraniAutori = SortirajAutore(_filtriraniAutori, _autorSortKolona, _autorSortSmjer).ToList();
            _autorUkupnoStrana = Math.Max(1, (int)Math.Ceiling(sortiraniAutori.Count / (double)VelicinaStranice));
            _autorStranica = Math.Clamp(_autorStranica, 1, _autorUkupnoStrana);

            Autori.Clear();
            foreach (var a in sortiraniAutori.Skip((_autorStranica - 1) * VelicinaStranice).Take(VelicinaStranice))
                Autori.Add(new AutorDTO(a));

            // Knjige
            var sortiraneKnjige = SortirajKnjige(_filtriraneKnjige, _knjigaSortKolona, _knjigaSortSmjer).ToList();
            _knjigaUkupnoStrana = Math.Max(1, (int)Math.Ceiling(sortiraneKnjige.Count / (double)VelicinaStranice));
            _knjigaStranica = Math.Clamp(_knjigaStranica, 1, _knjigaUkupnoStrana);

            Knjige.Clear();
            foreach (var k in sortiraneKnjige.Skip((_knjigaStranica - 1) * VelicinaStranice).Take(VelicinaStranice))
                Knjige.Add(new KnjigaDTO(k));

            // Dugmad i tekst za aktivni tab
            string format = TranslationSource.Instance["PageFormat"];
            string aktivanTab = NazivAktivnogTaba();

            if (aktivanTab.Equals("Knjige", StringComparison.OrdinalIgnoreCase))
            {
                TxtStranica.Text = string.Format(format, _knjigaStranica, _knjigaUkupnoStrana);
                bool mozePaginirati = _knjigaSortAktivno && _knjigaUkupnoStrana > 1;
                BtnPrethodna.IsEnabled = mozePaginirati && _knjigaStranica > 1;
                BtnSljedeca.IsEnabled = mozePaginirati && _knjigaStranica < _knjigaUkupnoStrana;
            }
            else if (aktivanTab.Equals("Autori", StringComparison.OrdinalIgnoreCase))
            {
                TxtStranica.Text = string.Format(format, _autorStranica, _autorUkupnoStrana);
                bool mozePaginirati = _autorSortAktivno && _autorUkupnoStrana > 1;
                BtnPrethodna.IsEnabled = mozePaginirati && _autorStranica > 1;
                BtnSljedeca.IsEnabled = mozePaginirati && _autorStranica < _autorUkupnoStrana;
            }
            else
            {
                TxtStranica.Text = string.Format(format, 1, 1);
                BtnPrethodna.IsEnabled = false;
                BtnSljedeca.IsEnabled = false;
            }
        }

        private void PrethodnaStrana_Click(object sender, RoutedEventArgs e)
        {
            if (NazivAktivnogTaba().Equals("Knjige", StringComparison.OrdinalIgnoreCase))
                _knjigaStranica--;
            else
                _autorStranica--;

            OsvjeziPrikaz();
        }

        private void SljedecaStrana_Click(object sender, RoutedEventArgs e)
        {
            if (NazivAktivnogTaba().Equals("Knjige", StringComparison.OrdinalIgnoreCase))
                _knjigaStranica++;
            else
                _autorStranica++;

            OsvjeziPrikaz();
        }

        private void JezikSrpski_Click(object sender, RoutedEventArgs e) => _app.ChangeLanguage(SRB);
        private void JezikEngleski_Click(object sender, RoutedEventArgs e) => _app.ChangeLanguage(ENG);

        private void AutoriZelje_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPosjetilac == null)
            {
                MessageBox.Show(
                    this,
                    TranslationSource.Instance["MsgSelectVisitorFirst"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var sveKnjige = _knjigaController.SearchKnjige(string.Empty);
            var sviAutori = _autorController.SearchAutori(string.Empty);

            var autori = _posjetilacController.GetAutoriIzListeZelja(
                SelectedPosjetilac.Id,
                sveKnjige,
                sviAutori);

            var dialog = new AutoriListeZeljaWindow(
                $"{SelectedPosjetilac.Ime} {SelectedPosjetilac.Prezime}",
                autori)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            dialog.ShowDialog();
        }

        private void IzmjeniKnjigu()
        {
            if (SelectedKnjiga == null) return;

            var knjigaModel = SelectedKnjiga.ToKnjiga();
            var sviAutori = _autorController.SearchAutori(string.Empty).ToList();

            var autorKnjigaDao = new AutorKnjigaDAO();
            var trenutneVeze = autorKnjigaDao.GetAll()
                .Where(ak => ak.KnjigaId == knjigaModel.Id)
                .ToList();

            var prviLink = trenutneVeze.FirstOrDefault();
            var trenutniAutor = prviLink != null
                ? sviAutori.FirstOrDefault(a => a.Id == prviLink.AutorId)
                : null;

            var dialog = new IzmeniKnjiguWindow(knjigaModel, sviAutori, trenutniAutor)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (dialog.ShowDialog() == true)
            {
                _knjigaController.Update(dialog.Knjiga);

                if (dialog.AutorPromijenjen)
                {
                    autorKnjigaDao.RemoveAllByKnjiga(dialog.Knjiga.Id);

                    if (dialog.IzabraniAutor != null)
                    {
                        autorKnjigaDao.AddAutorKnjiga(new AutorKnjiga
                        {
                            AutorId = dialog.IzabraniAutor.Id,
                            KnjigaId = dialog.Knjiga.Id
                        });
                    }
                }

                Update();
            }
        }

        private void KnjigeIzdavaca_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedIzdavac == null)
            {
                MessageBox.Show(
                    this,
                    TranslationSource.Instance["MsgSelectPublisherFirst"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var sveKnjige = _knjigaController.SearchKnjige(string.Empty);
            var knjigeIzdavaca = _izdavacController.GetKnjigeIzdavaca(SelectedIzdavac.Model, sveKnjige);

            var dialog = new KnjigeIzdavacaWindow(SelectedIzdavac.Naziv, knjigeIzdavaca)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            dialog.ShowDialog();
        }

        private void AutoriIzdavaca_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedIzdavac == null)
            {
                MessageBox.Show(
                    this,
                    TranslationSource.Instance["MsgSelectPublisherFirst"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var sveKnjige = _knjigaController.SearchKnjige(string.Empty);
            var sviAutori = _autorController.SearchAutori(string.Empty);
            var autoriIzdavaca = _izdavacController.GetAutoriIzdavaca(
                SelectedIzdavac.Model,
                sveKnjige,
                sviAutori);

            var adresePoId = _adresaDao.GetAllAdrese()
                .GroupBy(a => a.Id)
                .ToDictionary(g => g.Key, g => g.First());

            string FormatAdresu(int adresaId)
            {
                if (!adresePoId.TryGetValue(adresaId, out var adr))
                    return string.Empty;

                var deoUlice = $"{adr.Ulica} {adr.Broj}".Trim();
                var deoGrada = string.Join(", ", new[] { adr.Grad, adr.Drzava }.Where(s => !string.IsNullOrWhiteSpace(s)));
                return string.Join(", ", new[] { deoUlice, deoGrada }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }

            var dialog = new AutoriIzdavacaWindow(
                SelectedIzdavac.Naziv,
                autoriIzdavaca,
                FormatAdresu)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            dialog.ShowDialog();
        }
        private void PostaviSefaIzdavaca_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedIzdavac == null)
            {
                MessageBox.Show(
                    "Prvo izaberite izdavača.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            Izdavac izdavac = SelectedIzdavac.Model;

            List<Autor> kandidati = _izdavacController.GetAutoriIzdavaca(
                    izdavac,
                    _knjigaController.SearchKnjige(string.Empty),
                    _autorController.SearchAutori(string.Empty))
                .Where(a => a.GodineIskustva >= 5)
                .ToList();

            if (kandidati.Count == 0)
            {
                MessageBox.Show(
                    "Ovaj izdavač nema autora sa najmanje 5 godina iskustva.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var dialog = new OdaberiAutoraWindow(kandidati)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (dialog.ShowDialog() != true || dialog.SelektovaniAutor == null)
                return;

            bool uspjesno = _izdavacController.PostaviSefaIzdavaca(
                izdavac.Id,
                dialog.SelektovaniAutor.Id);

            if (!uspjesno)
            {
                MessageBox.Show(
                    "Šef nije postavljen. Provjerite da autor ima najmanje 5 godina iskustva.",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Update();
        }

        private void TabelaPosjetilaca_Sorting(
    object sender,
    DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string kolona = e.Column.SortMemberPath;
            if (string.IsNullOrWhiteSpace(kolona))
                return;

            ListSortDirection smjer =
                e.Column.SortDirection == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;

            foreach (var c in TabelaPosjetilaca.Columns)
                c.SortDirection = null;

            e.Column.SortDirection = smjer;

            IEnumerable<PosjetilacDTO> sortirani = kolona switch
            {
                "BrojClanskeKarte" => smjer == ListSortDirection.Ascending
                    ? Posjetioci.OrderBy(p => p.BrojClanskeKarte, StringComparer.CurrentCultureIgnoreCase)
                    : Posjetioci.OrderByDescending(p => p.BrojClanskeKarte, StringComparer.CurrentCultureIgnoreCase),

                "Ime" => smjer == ListSortDirection.Ascending
                    ? Posjetioci.OrderBy(p => p.Ime, StringComparer.CurrentCultureIgnoreCase)
                    : Posjetioci.OrderByDescending(p => p.Ime, StringComparer.CurrentCultureIgnoreCase),

                "Prezime" => smjer == ListSortDirection.Ascending
                    ? Posjetioci.OrderBy(p => p.Prezime, StringComparer.CurrentCultureIgnoreCase)
                    : Posjetioci.OrderByDescending(p => p.Prezime, StringComparer.CurrentCultureIgnoreCase),

                "TrenutnaGodinaClanstva" => smjer == ListSortDirection.Ascending
                    ? Posjetioci.OrderBy(p => p.TrenutnaGodinaClanstva)
                    : Posjetioci.OrderByDescending(p => p.TrenutnaGodinaClanstva),

                "Status" => smjer == ListSortDirection.Ascending
                    ? Posjetioci.OrderBy(p => p.Status)
                    : Posjetioci.OrderByDescending(p => p.Status),

                "ProsecnaOcenaRecenzija" => smjer == ListSortDirection.Ascending
                    ? Posjetioci.OrderBy(p => p.ProsecnaOcenaRecenzija)
                    : Posjetioci.OrderByDescending(p => p.ProsecnaOcenaRecenzija),

                _ => Posjetioci
            };

            List<PosjetilacDTO> rezultat = sortirani.ToList();
            Posjetioci.Clear();

            foreach (PosjetilacDTO posjetilac in rezultat)
                Posjetioci.Add(posjetilac);
        }
        private void OtvoriIzdavace_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedIndex = 3;
        }


    }

}