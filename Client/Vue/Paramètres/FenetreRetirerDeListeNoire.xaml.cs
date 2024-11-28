using Client.Model.Prospectss;
using Client.Reseau;
using Client.VueModel;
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

namespace Client.Vue.Paramètres
{
    /// <summary>
    /// Logique d'interaction pour FenetreRetirerDeListeNoire.xaml
    /// </summary>
    public partial class FenetreRetirerDeListeNoire : Window
    {
        private IProspectDAO _prospectDAO;
        public FenetreRetirerDeListeNoire()
        {
            InitializeComponent();
            _prospectDAO = new ProspectDAO();
            textBoxRetirerListeNoire.Text = "";


        }

        private async void ButtonRetirerListeNoire_Click(object sender, RoutedEventArgs e)
        {
            if((!textBoxRetirerListeNoire.Text.All(chiffre => char.IsDigit(chiffre))) || textBoxRetirerListeNoire.Text.Length != 10)
            {
                MessageBox.Show("Veuillez entrer un numéro de téléphone valide (10 chiffres)");
                return;
            }
            ApiReponse apiReponse = await _prospectDAO.RetirerListeNoireProspect(textBoxRetirerListeNoire.Text);
            switch (apiReponse.Success)
            {
                case 0:
                    MessageBox.Show(apiReponse.Message, "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                    break;
                default:
                    MessageBox.Show(apiReponse.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;

            }
        }
    }
}
