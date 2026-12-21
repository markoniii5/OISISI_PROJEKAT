using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using SajamKnjiga.GUI.Views;

namespace SajamKnjiga.GUI.Views
{
    public partial class PosjetilacWindow : Window
    {
        public PosjetilacDTO PosjetilacDto { get; }
        public ObservableCollection<Adresa> Adrese { get; }
        public ObservableCollection<ZeljaPrikazRow> ZeljeKnjige { get; } = new();

        private readonly Func<int, string>? _resolveAutori;
        private readonly Func<Knjiga, string>? _resolveIzdavac;
        public ObservableCollection<Kupovina> KupljeneKnjige { get; } = new();
        public Array Statusi { get; }

        private readonly PosjetilacController _posjetilacController;
        private readonly IEnumerable<Knjiga>? _sveKnjige;
        private readonly int? _pocetnaAdresaId;
        private readonly string _pocetniTekstAdrese;

        public PosjetilacWindow(
            PosjetilacController posjetilacController,
            IEnumerable<Adresa> adrese,
            PosjetilacDTO? postojeciPosjetilac = null,
            IEnumerable<Knjiga>? sveKnjige = null,
            Func<int, string>? resolveAutori = null,
            Func<Knjiga, string>? resolveIzdavac = null)
        {
            InitializeComponent();

            _posjetilacController = posjetilacController;
            _sveKnjige = sveKnjige;
            _resolveAutori = resolveAutori;
            _resolveIzdavac = resolveIzdavac;
            Adrese = new ObservableCollection<Adresa>(adrese);
            Statusi = Enum.GetValues(typeof(StatusPosjetioca));

            PosjetilacDto = postojeciPosjetilac == null
                ? new PosjetilacDTO()
                : new PosjetilacDTO
                {
                    Id = postojeciPosjetilac.Id,
                    Ime = postojeciPosjetilac.Ime,
                    Prezime = postojeciPosjetilac.Prezime,
                    DatumRodjenja = postojeciPosjetilac.DatumRodjenja,
                    AdresaId = postojeciPosjetilac.AdresaId,
                    KontaktTelefon = postojeciPosjetilac.KontaktTelefon,
                    Email = postojeciPosjetilac.Email,
                    BrojClanskeKarte = postojeciPosjetilac.BrojClanskeKarte,
                    TrenutnaGodinaClanstva = postojeciPosjetilac.TrenutnaGodinaClanstva,
                    Status = postojeciPosjetilac.Status,
                    ProsecnaOcenaRecenzija = postojeciPosjetilac.ProsecnaOcenaRecenzija
                };

            _pocetnaAdresaId = postojeciPosjetilac?.AdresaId;

            Adresa? postojecaAdresa =
                Adrese.FirstOrDefault(a => a.Id == PosjetilacDto.AdresaId);

            PosjetilacDto.AdresaTekst = postojecaAdresa == null
                ? string.Empty
                : FormatAdresa(postojecaAdresa);

            _pocetniTekstAdrese = PosjetilacDto.AdresaTekst;

            Title = postojeciPosjetilac == null
                ? "Dodavanje posjetioca"
                : "Izmjena posjetioca";

            if (postojeciPosjetilac == null)
                PosjetilacDto.DatumRodjenja = DateTime.Today;

            DataContext = this;
            PosjetilacDto.PropertyChanged += PosjetilacDto_PropertyChanged;

            ProvjeriValidnost();

            if (postojeciPosjetilac != null && _sveKnjige != null)
            {
                UcitajZelje(_sveKnjige);
                UcitajKupovine(_sveKnjige);
            }
        }

        private static string FormatAdresa(Adresa adresa)
        {
            string ulicaIBroj = $"{adresa.Ulica} {adresa.Broj}".Trim();

            return string.Join(
                ", ",
                new[] { ulicaIBroj, adresa.Grad, adresa.Drzava }
                    .Where(dio => !string.IsNullOrWhiteSpace(dio)));
        }

        private static bool TryParseAdresa(string tekst, out Adresa adresa)
        {
            adresa = null!;

            string[] dijelovi = tekst.Split(
                ',',
                StringSplitOptions.TrimEntries |
                StringSplitOptions.RemoveEmptyEntries);

            // Format: "Ulica i broj, Grad" ili "Ulica i broj, Grad, Država".
            if (dijelovi.Length < 2 || dijelovi.Length > 3)
                return false;

            int razmak = dijelovi[0].LastIndexOf(' ');
            if (razmak <= 0 || razmak == dijelovi[0].Length - 1)
                return false;

            string ulica = dijelovi[0][..razmak].Trim();
            string broj = dijelovi[0][(razmak + 1)..].Trim();
            string grad = dijelovi[1].Trim();
            string drzava = dijelovi.Length == 3 ? dijelovi[2].Trim() : string.Empty;

            if (string.IsNullOrWhiteSpace(ulica) ||
                string.IsNullOrWhiteSpace(broj) ||
                string.IsNullOrWhiteSpace(grad))
                return false;

            adresa = new Adresa(ulica, broj, grad, drzava);
            return true;
        }

        private void PosjetilacDto_PropertyChanged(
            object? sender,
            PropertyChangedEventArgs e)
        {
            ProvjeriValidnost();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ProvjeriValidnost();
        }

        private void ProvjeriValidnost()
        {
            if (PotvrdiDugme == null || PosjetilacDto == null)
                return;

            PotvrdiDugme.IsEnabled =
                !string.IsNullOrWhiteSpace(PosjetilacDto.Ime) &&
                !string.IsNullOrWhiteSpace(PosjetilacDto.Prezime) &&
                PosjetilacDto.DatumRodjenja != default &&
                TryParseAdresa(PosjetilacDto.AdresaTekst, out _) &&
                !string.IsNullOrWhiteSpace(PosjetilacDto.KontaktTelefon) &&
                PosjetilacDto.Email.Contains('@') &&
                !string.IsNullOrWhiteSpace(PosjetilacDto.BrojClanskeKarte) &&
                PosjetilacDto.TrenutnaGodinaClanstva > 0 &&
                PosjetilacDto.ProsecnaOcenaRecenzija >= 0 &&
                PosjetilacDto.ProsecnaOcenaRecenzija <= 5;
        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            if (!PotvrdiDugme.IsEnabled)
                return;

            if (_pocetnaAdresaId.HasValue &&
                PosjetilacDto.AdresaTekst == _pocetniTekstAdrese)
            {
                PosjetilacDto.AdresaId = _pocetnaAdresaId.Value;
            }
            else
            {
                if (!TryParseAdresa(PosjetilacDto.AdresaTekst, out Adresa novaAdresa))
                    return;

                Adresa? postojecaAdresa = Adrese.FirstOrDefault(a =>
                    string.Equals(a.Ulica, novaAdresa.Ulica, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(a.Broj, novaAdresa.Broj, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(a.Grad, novaAdresa.Grad, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(a.Drzava, novaAdresa.Drzava, StringComparison.OrdinalIgnoreCase));

                Adresa sacuvanaAdresa = postojecaAdresa
                    ?? _posjetilacController.AddAdresa(novaAdresa);

                PosjetilacDto.AdresaId = sacuvanaAdresa.Id;
            }

            DialogResult = true;
            Close();
        }

        private ZeljaPrikazRow NapraviZeljaRow(Knjiga knjiga)
        {
            string autori = _resolveAutori?.Invoke(knjiga.Id) ?? string.Empty;
            string izdavac = _resolveIzdavac?.Invoke(knjiga) ?? string.Empty;
            return new ZeljaPrikazRow(knjiga, autori, izdavac);
        }

        private void UcitajZelje(IEnumerable<Knjiga> sveKnjige)
        {
            ZeljeKnjige.Clear();

            foreach (Knjiga knjiga in
                     _posjetilacController.GetZeljePosjetioca(PosjetilacDto.Id, sveKnjige))
            {
                ZeljeKnjige.Add(NapraviZeljaRow(knjiga));
            }
        }


        private void DodajZelju_Click(object sender, RoutedEventArgs e)
        {
            if (_sveKnjige == null)
            {
                MessageBox.Show(
                    "Otvorite izmjenu sačuvanog posjetioca da biste dodali knjigu na listu želja.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            List<Knjiga> dostupneKnjige =
                _posjetilacController.GetKnjigeZaListuZelja(
                    PosjetilacDto.Id,
                    _sveKnjige);

            if (dostupneKnjige.Count == 0)
            {
                MessageBox.Show(
                    "Nema knjiga koje se mogu dodati na listu želja.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var dialog = new OdaberiKnjiguWindow(dostupneKnjige)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (dialog.ShowDialog() != true || dialog.IzabranaKnjiga == null)
                return;

            bool dodata = _posjetilacController.DodajKnjiguUListuZelja(
                PosjetilacDto.Id,
                dialog.IzabranaKnjiga.Id);

            if (dodata)
                ZeljeKnjige.Add(NapraviZeljaRow(dialog.IzabranaKnjiga));
        }





        private void ObrisiZelju_Click(object sender, RoutedEventArgs e)
        {
            if (ZeljeGrid.SelectedItem is not ZeljaPrikazRow red)
            {
                MessageBox.Show(
                    this,
                    "Izaberite knjigu iz liste želja za uklanjanje.",
                    "Upozorenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult potvrda = MessageBox.Show(
                this,
                "Da li ste sigurni da želite da uklonite knjigu iz liste želja?",
                "Uklanjanje knjige",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question,
                MessageBoxResult.No);

            if (potvrda != MessageBoxResult.Yes)
                return;

            _posjetilacController.UkloniKnjiguIzListeZelja(
                PosjetilacDto.Id,
                red.Knjiga.Id);

            ZeljeKnjige.Remove(red);
        }

        private void KupovinaZelje_Click(object sender, RoutedEventArgs e)
        {
            if (ZeljeGrid.SelectedItem is not ZeljaPrikazRow red)
            {
                MessageBox.Show(
                    this,
                    TranslationSource.Instance["MsgSelectBookForPurchase"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Knjiga izabranaKnjiga = red.Knjiga;

            var dialog = new KupovinaKnjigeWindow(izabranaKnjiga)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (dialog.ShowDialog() != true)
                return;

            var novaKupovina = new Kupovina
            {
                PosjetilacId = PosjetilacDto.Id,
                KnjigaId = izabranaKnjiga.Id,
                KnjigaObj = izabranaKnjiga,
                Ocjena = dialog.RezultatOcena,
                DatumKupovine = dialog.RezultatDatumKupovine
            };

            _posjetilacController.UkloniKnjiguIzListeZelja(
                PosjetilacDto.Id,
                izabranaKnjiga.Id);

            _posjetilacController.AddKupovina(novaKupovina);

            ZeljeKnjige.Remove(red);
            KupljeneKnjige.Add(novaKupovina);
        }
        private void PonistiKupovinu_Click(object sender, RoutedEventArgs e)
        {
            if (KupljeneGrid.SelectedItem is not Kupovina kupovina)
            {
                MessageBox.Show(
                    this,
                    "Izaberite kupovinu koju želite poništiti.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            MessageBoxResult potvrda = MessageBox.Show(
                this,
                "Poništiti kupovinu i vratiti knjigu na listu želja?",
                "Potvrda",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (potvrda != MessageBoxResult.Yes)
                return;

            if (!_posjetilacController.UkloniKupovinu(kupovina.Id))
                return;

            _posjetilacController.DodajKnjiguUListuZelja(
                PosjetilacDto.Id,
                kupovina.KnjigaId);

            KupljeneKnjige.Remove(kupovina);

            Knjiga? knjiga = _sveKnjige?.FirstOrDefault(
                k => k.Id == kupovina.KnjigaId);

            if (knjiga != null && !ZeljeKnjige.Any(r => r.Knjiga.Id == knjiga.Id))
            {
                ZeljeKnjige.Add(NapraviZeljaRow(knjiga));
            }
        }

        private void UcitajKupovine(IEnumerable<Knjiga> sveKnjige)
        {
            KupljeneKnjige.Clear();

            foreach (Kupovina kupovina in
                     _posjetilacController.GetKupovinePosjetioca(PosjetilacDto.Id))
            {
                Knjiga? knjiga = sveKnjige.FirstOrDefault(k => k.Id == kupovina.KnjigaId);
                if (knjiga == null)
                    continue;

                kupovina.KnjigaObj = knjiga;
                KupljeneKnjige.Add(kupovina);
            }
        }

        public sealed class ZeljaPrikazRow
        {
            public Knjiga Knjiga { get; }
            public int Id => Knjiga.Id;
            public string Isbn => Knjiga.Isbn;
            public string Naziv => Knjiga.Naziv;
            public string Zanr => Knjiga.Zanr;
            public int GodinaIzdanja => Knjiga.GodinaIzdanja;
            public decimal Cena => Knjiga.Cena;
            public string AutoriPrikaz { get; }
            public string IzdavacPrikaz { get; }

            public ZeljaPrikazRow(Knjiga knjiga, string autoriPrikaz, string izdavacPrikaz)
            {
                Knjiga = knjiga;
                AutoriPrikaz = autoriPrikaz;
                IzdavacPrikaz = izdavacPrikaz;
            }
        }
    }
}
