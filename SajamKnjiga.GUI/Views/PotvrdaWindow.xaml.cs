using System.Windows;

namespace SajamKnjiga.GUI.Views
{
    public partial class PotvrdaWindow : Window
    {
        public string Poruka { get; }

        public PotvrdaWindow(string naslov, string poruka)
        {
            InitializeComponent();
            Title = naslov;
            Poruka = poruka;
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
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