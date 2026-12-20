using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace SajamKnjiga.GUI.Views
{
    public partial class PosjetilacWindow : Window
    {
        public PosjetilacDTO PosjetilacDto { get; }
        public ObservableCollection<Adresa> Adrese { get; }
        public ObservableCollection<Knjiga> ZeljeKnjige { get; } = new();
        public ObservableCollection<Kupovina> KupljeneKnjige { get; } = new();
        public Array Statusi { get; }

        private readonly PosjetilacController _posjetilacController;
        private readonly Posjetilac? _posjetilacObj;
        private readonly IEnumerable<Knjiga>? _sveKnjige;
        public PosjetilacWindow(
              PosjetilacController posjetilacController,
              IEnumerable<Adresa> adrese,
              PosjetilacDTO? postojeciPosjetilac = null,
              IEnumerable<Knjiga>? sveKnjige = null)
        {
            InitializeComponent();

            _posjetilacController = posjetilacController;
            _sveKnjige = sveKnjige;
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

            Title = postojeciPosjetilac == null
                ? "Dodavanje posjetioca"
                : "Izmjena posjetioca";

            if (postojeciPosjetilac == null)
                PosjetilacDto.DatumRodjenja = DateTime.Today;

            DataContext = this;
            PosjetilacDto.PropertyChanged += PosjetilacDto_PropertyChanged;

            ProvjeriValidnost();

            if (postojeciPosjetilac != null && _sveKnjige != null)
                UcitajZelje(_sveKnjige);
        }

        private void PosjetilacDto_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            ProvjeriValidnost();
        }

        private void Adresa_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
                AdresaComboBox.SelectedItem is Adresa &&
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

            DialogResult = true;
            Close();
        }

        private void DodajAdresu_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AdresaWindow
            {
                Owner = this
            };

            if (dialog.ShowDialog() != true || dialog.NovaAdresa is null)
                return;

            Adresa sacuvanaAdresa =
                _posjetilacController.AddAdresa(dialog.NovaAdresa);

            Adrese.Add(sacuvanaAdresa);
            AdresaComboBox.SelectedItem = sacuvanaAdresa;
            PosjetilacDto.AdresaId = sacuvanaAdresa.Id;

            ProvjeriValidnost();
        }

        private void UcitajZelje(IEnumerable<Knjiga> sveKnjige)
        {
            ZeljeKnjige.Clear();
            if (PosjetilacDto.Id < 0)
                return;

            foreach (var knjiga in _posjetilacController.GetZeljePosjetioca(PosjetilacDto.Id, sveKnjige))
            {
                ZeljeKnjige.Add(knjiga);
            }
        }
        private void DodajZelju_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ObrisiZelju_Click(object sender, RoutedEventArgs e)
        {
            if (ZeljeGrid.SelectedItem is not Knjiga izabranaKnjiga)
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

            _posjetilacController.UkloniKnjiguIzListeZelja(PosjetilacDto.Id, izabranaKnjiga.Id);
            ZeljeKnjige.Remove(izabranaKnjiga);
            _posjetilacObj?.Zelje.RemoveAll(k => k.Id == izabranaKnjiga.Id);
        }

        private void KupovinaZelje_Click(object sender, RoutedEventArgs e)
        {
            if (ZeljeGrid.SelectedItem is not Knjiga izabranaKnjiga)
            {
                MessageBox.Show(
                    this,
                    TranslationSource.Instance["MsgSelectBookForPurchase"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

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
                Ocjena = dialog.RezultatOcena,
                DatumKupovine = dialog.RezultatDatumKupovine
            };

            _posjetilacController.UkloniKnjiguIzListeZelja(PosjetilacDto.Id, izabranaKnjiga.Id);
            ZeljeKnjige.Remove(izabranaKnjiga);
            _posjetilacObj?.Zelje.RemoveAll(k => k.Id == izabranaKnjiga.Id);

            KupljeneKnjige.Add(novaKupovina);
        }
    }
}