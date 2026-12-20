using SajamKnjiga.GUI.Localization;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Windows;

namespace SajamKnjiga.GUI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public void ChangeLanguage(string cultureName)
        {
            var culture = new CultureInfo(cultureName);
            TranslationSource.Instance.CurrentCulture = culture;
        }
    }

}
