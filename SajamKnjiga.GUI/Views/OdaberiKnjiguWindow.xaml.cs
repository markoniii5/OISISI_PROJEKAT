using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.Views
{
    public partial class OdaberiKnjiguWindow : Window
    {
        public Knjiga? IzabranaKnjiga { get; private set; }

        public OdaberiKnjiguWindow(IEnumerable<Knjiga> knjige)
        {
            InitializeComponent();
            KnjigeGrid.ItemsSource = knjige.ToList();
        }

        private void KnjigeGrid_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            PotvrdiDugme.IsEnabled =
                KnjigeGrid.SelectedItem is Knjiga;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            IzabranaKnjiga = KnjigeGrid.SelectedItem as Knjiga;

            if (IzabranaKnjiga != null)
                DialogResult = true;
        }
    }
}
