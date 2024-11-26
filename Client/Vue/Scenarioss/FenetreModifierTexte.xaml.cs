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
using System.Windows.Shapes;

namespace Client.Vue.Scenarioss
{
    /// <summary>
    /// Logique d'interaction pour FenetreModifierTexte.xaml
    /// </summary>
    public partial class FenetreModifierTexte : Window
    {
        private Button btnAModifie;

        public FenetreModifierTexte(Button bouton)
        {
            InitializeComponent();
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Ressources/logo.ico"));

            btnAModifie = bouton;
            texteBtn.Text = bouton.Content.ToString();
        }

        private void btnValider_Click(object sender, RoutedEventArgs e)
        {
            btnAModifie.Content = texteBtn.Text;
            this.Close();
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
