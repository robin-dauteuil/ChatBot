using System.Configuration;
using System.Data;
using System.Globalization;
using System.Windows;
using HandyControl.Tools;

namespace Client
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            // Define global culture information for reliable double conversions
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            // Set default handy control language to french
            ConfigHelper.Instance.SetLang("fr");
        }
    }

}
