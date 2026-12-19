using SajamKnjiga.GUI.DTO;
using System;
using System.ComponentModel;
using System.Windows;

namespace SajamKnjiga.GUI.Views
{
    public partial class AutorWindow : Window
    {
        public AutorDTO AutorDto { get; set; }

        public AutorWindow(AutorDTO? postojećiAutor = null)
        {
            InitializeComponent();

            AutorDto = postojećiAutor != null
                ? new AutorDTO
                {
                    Id = postojećiAutor.Id,
                    Ime = postojećiAutor.Ime,
                    Prezime = postojećiAutor.Prezime,
                    BrojLicneKarte = postojećiAutor.BrojLicneKarte,
                    DatumRodjenja = postojećiAutor.DatumRodjenja,
                    Email = postojećiAutor.Email,
                    AdresaId = postojećiAutor.AdresaId,
                    Telefon = postojećiAutor.Telefon,
                    GodineIskustva = postojećiAutor.GodineIskustva
                }
                : new AutorDTO();

            DataContext = this;
            AutorDto.PropertyChanged += AutorDto_PropertyChanged;
            ProvjeriValidnost();
        }

        private void AutorDto_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            ProvjeriValidnost();
        }

        private void ProvjeriValidnost()
        {
            if (PotvrdiDugme == null) return;

            PotvrdiDugme.IsEnabled =
                !string.IsNullOrWhiteSpace(AutorDto.Ime) &&
                !string.IsNullOrWhiteSpace(AutorDto.Prezime) &&
                !string.IsNullOrWhiteSpace(AutorDto.BrojLicneKarte) &&
                !string.IsNullOrWhiteSpace(AutorDto.Email);
        }
        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}