using Client.Model;
using Client.VueModel;
using Model;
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

namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour FenetreModificationProspect.xaml
    /// </summary>
    public partial class FenetreModificationProspect : Window
    {
        private ProspectsVM prospectsVM;
        private ProspectVM prospectVM;
        private Prospect prospectEtatInitial;
        private Prospect prospectAModifier;

        private int textBoxCount;
        private List<string> sources;
        private int maxSources;

        public FenetreModificationProspect(ProspectsVM prospectsvm, ProspectVM prospectvm)
        {
            InitializeComponent();
            this.ResizeMode = ResizeMode.NoResize;

            prospectsVM = prospectsvm; //liste de prospects pour mettre à jour la liste (si modification)
            prospectVM = prospectvm; // ProspectVM du model a modifier

            prospectEtatInitial = prospectVM.model; // Pour vérifier si des modifications ont été faites
            prospectAModifier = prospectVM.model; // Prospect à modifier avec les nouvelles données


            //Préremplissage des TextBox avec les données du prospect
            NomTextBox.Text = prospectVM.model.nom;
            PrenomTextBox.Text = prospectVM.model.prenom;
            TelephoneTextBox.Text = prospectVM.model.telephone;

            //Initialisation info textbox des sources
            textBoxCount = 1; //Nombre de textbox actuel
            maxSources = 3; //Nombre maximum de textbox

            Loaded += InitialisationSourcesTextBox;

        }
        private async void InitialisationSourcesTextBox(object sender, RoutedEventArgs e)
        {
            sources = (await prospectsVM.RecupererSourcesDeProspect(prospectVM.model.idProspect));

            // verifier si des sources existent mais il y en a forcément une
            if (sources.Count > 0)
            {
                
                TextBox premiereTextBox = (TextBox)((Border)SourceStackPanel.Children[1]).Child;
                premiereTextBox.Text = sources[0];
                textBoxCount = 1; // textBoxCount à 1 car la premiere TextBox est déjà forcément remplie

                // Ajouter les autres sources si necessaire
                for (int i = 1; i < sources.Count && textBoxCount < maxSources; i++)
                {
                    addSourcesTextBox();
                    TextBox newTextBox = (TextBox)((Border)((StackPanel)SourceStackPanel.Children[i + 1]).Children[0]).Child;
                    newTextBox.Text = sources[i];
                }
            }
        }

        private void Button_ModifierProspect(object sender, RoutedEventArgs e)
        {
            prospectAModifier.nom = NomTextBox.Text;
            prospectAModifier.prenom = PrenomTextBox.Text;
            prospectAModifier.telephone = TelephoneTextBox.Text;

            prospectsVM.ModifierProspect(prospectVM);

            this.Close();

        }

        private void Button_Annuler(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void AddSourceButton(object sender, RoutedEventArgs e)
        {
            addSourcesTextBox();
        }
        private void addSourcesTextBox()
        {
            if (textBoxCount < 3)
            {
                //la nouvelle textbox et sa bordure
                TextBox newTextBox = new TextBox
                {
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Width = 205,
                    Height = 24
                };

                Border newBorder = new Border
                {
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5),
                    Background = Brushes.White,
                    Padding = new Thickness(0),
                    Width = 205,
                    Height = 24,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(22, 0, 22, 3),
                    Child = newTextBox
                };

                StackPanel textBoxPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                };

                textBoxPanel.Children.Add(newBorder);

                //le bouton pour enlever la textbox
                Button removeButton = new Button
                {
                    Width = 10,
                    Height = 10,
                    Background = new SolidColorBrush(Color.FromRgb(0, 112, 192)),
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(0),
                    Foreground = Brushes.White,
                    FontSize = 5,
                    FontWeight = FontWeights.Bold,
                    Content = "-",
                };

                //l'action du clic du bouton
                removeButton.Click += (s, args) =>
                {
                    SourceStackPanel.Children.Remove(textBoxPanel);
                    textBoxCount--;
                    ((Button)ButtonAddSource).IsEnabled = true;
                };

                textBoxPanel.Children.Add(removeButton);
                SourceStackPanel.Children.Add(textBoxPanel);
                textBoxCount++;
            }

            if (textBoxCount >= 3)
            {
                ((Button)ButtonAddSource).IsEnabled = false;
            }
        }
    }
}
