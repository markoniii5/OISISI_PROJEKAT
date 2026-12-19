using SajamKnjiga.GUI.DTO;
using System.ComponentModel;
using System.Windows;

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
            KnjigaDto.PropertyChanged += KnjigaDto_PropertyChanged;
            ProvjeriValidnost();
        }

        private void KnjigaDto_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            ProvjeriValidnost();
        }

        private void ProvjeriValidnost()
        {
            if (PotvrdiDugme == null) return;

            PotvrdiDugme.IsEnabled =
                !string.IsNullOrWhiteSpace(KnjigaDto.Isbn) &&
                !string.IsNullOrWhiteSpace(KnjigaDto.Naziv) &&
                !string.IsNullOrWhiteSpace(KnjigaDto.Zanr) &&
                KnjigaDto.Cena >= 0 &&
                KnjigaDto.GodinaIzdanja > 0;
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