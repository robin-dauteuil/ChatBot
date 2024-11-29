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

namespace Client.Vue.Paramètres
{
    /// <summary>
    /// Logique d'interaction pour PageListeNoire.xaml
    /// </summary>
    public partial class PageListeNoire : Page
    {
        public PageListeNoire(Frame frame)
        {
            InitializeComponent();
        }

        private void ButtonRetirerListeNoire_Click(object sender, RoutedEventArgs e)
        {
            FenetreRetirerDeListeNoire fenetreRetirerDeListeNoire = new FenetreRetirerDeListeNoire();
            fenetreRetirerDeListeNoire.Show();
        }
    }
}
