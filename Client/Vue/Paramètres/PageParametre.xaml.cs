using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Client.Vue.Conversationss;
using Client.Vue.Prospectss;
using Client.Vue.Scenarioss;
using Client.VueModel.Prospectss;
using HandyControl.Controls;
using HandyControl.Data;

namespace Client.Vue.Paramètres
{
    /// <summary>
    /// Logique d'interaction pour PageParametre.xaml
    /// </summary>
    public partial class PageParametre : Page
    {
        private SideMenuItem _previousSelectedItem;

        public PageParametre(Frame frame)
        {
            InitializeComponent();
            Loaded += OnMainWindowLoaded;

        }
        private void OnMainWindowLoaded(object sender, RoutedEventArgs e)
        {
            listeNoireMenu.IsSelected = true;
            ContentFrame.Navigate(new PageListeNoire(ContentFrame));
        }
        private void SideMenuSelectionChanged(object sender, FunctionEventArgs<object> e)
        {
            if (e.Info is SideMenuItem selectedItem)
            {
                switch (selectedItem.Header.ToString())
                {
                    case "Liste Noire":
                        ContentFrame.Navigate(new PageListeNoire(ContentFrame));
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
