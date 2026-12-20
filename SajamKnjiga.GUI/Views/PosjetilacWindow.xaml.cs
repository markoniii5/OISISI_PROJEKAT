using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.DTO;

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

        public PosjetilacWindow(
              PosjetilacController posjetilacController,
              IEnumerable<Adresa> adrese,
              PosjetilacDTO? postojeciPosjetilac = null)
        {
            InitializeComponent();

            _posjetilacController = posjetilacController;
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

        private void DodajZelju_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ObrisiZelju_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void KupovinaZelje_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}