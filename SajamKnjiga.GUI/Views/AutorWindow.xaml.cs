using System;
using System.Windows;
using SajamKnjiga.GUI.DTO;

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
        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AutorDto.Ime) || string.IsNullOrWhiteSpace(AutorDto.Prezime))
            {
                MessageBox.Show("Ime i prezime su obavezni.", "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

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