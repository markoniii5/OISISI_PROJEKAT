using System.Windows;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.Views
{
    public partial class KnjigaWindow : Window
    {
        public KnjigaDTO KnjigaDto { get; set; }

        public KnjigaWindow(KnjigaDTO? postojećaKnjiga = null)
        {
            InitializeComponent();

            KnjigaDto = postojećaKnjiga != null
                ? new KnjigaDTO
                {
                    Id = postojećaKnjiga.Id,
                    Isbn = postojećaKnjiga.Isbn,
                    Naziv = postojećaKnjiga.Naziv,
                    Cena = postojećaKnjiga.Cena,
                    GodinaIzdanja = postojećaKnjiga.GodinaIzdanja,
                    Zanr = postojećaKnjiga.Zanr,
                    BrojStrana = postojećaKnjiga.BrojStrana,
                    IzdavacId = postojećaKnjiga.IzdavacId
                }
                : new KnjigaDTO();

            DataContext = this;
        }

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(KnjigaDto.Naziv))
            {
                MessageBox.Show("Naziv knjige je obavezan.", "Greška",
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