using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Localization;

namespace SajamKnjiga.GUI.Views
{
    public partial class OdaberiAutoraWindow : Window
    {
        public ObservableCollection<Autor> Autori { get; }
        public Autor? SelektovaniAutor { get; set; }

        public OdaberiAutoraWindow(IEnumerable<Autor> autori)
        {
            InitializeComponent();

            Autori = new ObservableCollection<Autor>(autori.ToList());
            SelektovaniAutor = Autori.FirstOrDefault();

            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (SelektovaniAutor == null)
            {
                MessageBox.Show(
                    TranslationSource.Instance["MsgSelectAuthorFirst"],
                    TranslationSource.Instance["MsgWarningTitle"],
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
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

        private void ListaAutora_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelektovaniAutor != null)
            {
                DialogResult = true;
                Close();
            }
        }
    }
}