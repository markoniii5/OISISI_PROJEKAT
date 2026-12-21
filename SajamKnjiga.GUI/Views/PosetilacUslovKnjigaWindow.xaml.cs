using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using SajamKnjiga.Core.Controllers;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.Views
{
    public partial class PosetilacUslovKnjigaWindow : Window
    {
        private readonly PosjetilacController _controller;
        private readonly List<Knjiga> _knjige;

        public ObservableCollection<Posjetilac> ZeleObje { get; } = new();
        public ObservableCollection<Posjetilac> KupiliPrvuNeDrugu { get; } = new();

        public PosetilacUslovKnjigaWindow(
            IEnumerable<Knjiga> knjige,
            PosjetilacController controller)
        {
            InitializeComponent();

            _knjige = knjige.ToList();
            _controller = controller;

            PrvaKnjigaComboBox.ItemsSource = _knjige;
            DrugaKnjigaComboBox.ItemsSource = _knjige;
            DataContext = this;
        }

        private void Prikazi_Click(object sender, RoutedEventArgs e)
        {
            if (PrvaKnjigaComboBox.SelectedItem is not Knjiga prva ||
                DrugaKnjigaComboBox.SelectedItem is not Knjiga druga)
            {
                MessageBox.Show(
                    this,
                    "Izaberite obje knjige.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            if (prva.Id == druga.Id)
            {
                MessageBox.Show(
                    this,
                    "Izaberite dvije različite knjige.",
                    "Obavještenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            ZeleObje.Clear();
            foreach (Posjetilac posjetilac in
                     _controller.GetPosjetiociKojiZeleObjeKnjige(
                         prva.Id, druga.Id, _knjige))
            {
                ZeleObje.Add(posjetilac);
            }

            KupiliPrvuNeDrugu.Clear();
            foreach (Posjetilac posjetilac in
                     _controller.GetPosjetiociKojiSuKupiliPrvuAliNeDrugu(
                         prva.Id, druga.Id))
            {
                KupiliPrvuNeDrugu.Add(posjetilac);
            }
        }
    }
}
