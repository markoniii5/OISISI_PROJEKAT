using System.Collections.ObjectModel;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.Localization;

namespace SajamKnjiga.GUI.Views
{
    public partial class KnjigeIzdavacaWindow : Window
    {
        public ObservableCollection<KnjigaDTO> Knjige { get; } = new();

        public KnjigeIzdavacaWindow(string nazivIzdavaca, IEnumerable<Knjiga> knjige)
        {
            InitializeComponent();

            Title = string.Format(TranslationSource.Instance["PublisherBooksTitle"], nazivIzdavaca);
            NaslovTextBlock.Text = Title;

            foreach (var knjiga in knjige)
                Knjige.Add(new KnjigaDTO(knjiga));

            DataContext = this;
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}