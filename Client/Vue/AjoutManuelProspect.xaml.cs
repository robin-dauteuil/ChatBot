using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Xceed.Wpf.Toolkit;


namespace Client.Vue
{
    /// <summary>
    /// Logique d'interaction pour AjoutManuelProspect.xaml
    /// </summary>
    public partial class AjoutManuelProspect : Window
    {
        private ProspectsVM vueModel;

        private ProspectVM prospectVueModel;

        private int textBoxCount = 1;

        private List<WatermarkTextBox> sourcesTextBoxes = new List<WatermarkTextBox>(); // Liste pour stocker les TextBox créées

        public AjoutManuelProspect(ProspectsVM vueModel)
        {
            InitializeComponent();
            this.ResizeMode = ResizeMode.NoResize; //empêche le changement de taille de la fenêtre
            this.prospectVueModel = new ProspectVM();
            this.DataContext = this.prospectVueModel;
            this.vueModel = vueModel;
            sourcesTextBoxes.Add(this.SourceTextBox);                   
        }

        public ProspectVM ProspectVueModel
        {
            get { return prospectVueModel; }
            set
            {
                prospectVueModel = value;
                this.DataContext = this.prospectVueModel;
            }

        }

        /// <summary>
        /// Permet de vérifier si l'entrée dans la textbox est bien un chiffre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TelephoneTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, e.Text.Length - 1))
            {
                Regex regex = new Regex("[^0-9]+");
                e.Handled = regex.IsMatch(e.Text);
            }             
        }

        private void TelephoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string currentText = new string(TelephoneTextBox.Text.Where(char.IsDigit).ToArray());
            if (currentText.Length > 10)
            {
                currentText = currentText.Substring(0, 10);
            }

            // Formater le numéro de téléphone en groupes de 2 chiffres
            if (currentText.Length > 0)
            {
                currentText = string.Format("{0} {1} {2} {3} {4}",
                    currentText.Substring(0, Math.Min(2, currentText.Length)),
                    currentText.Length > 2 ? currentText.Substring(2, Math.Min(2, currentText.Length - 2)) : "",
                    currentText.Length > 4 ? currentText.Substring(4, Math.Min(2, currentText.Length - 4)) : "",
                    currentText.Length > 6 ? currentText.Substring(6, Math.Min(2, currentText.Length - 6)) : "",
                    currentText.Length > 8 ? currentText.Substring(8, Math.Min(2, currentText.Length - 8)) : "").Trim();
            }

            TelephoneTextBox.TextChanged -= TelephoneTextBox_TextChanged;
            TelephoneTextBox.Text = currentText;
            TelephoneTextBox.CaretIndex = TelephoneTextBox.Text.Length;
            TelephoneTextBox.TextChanged += TelephoneTextBox_TextChanged;
        }


        private void AddSourceButton(object sender, RoutedEventArgs e)
        {
            if (textBoxCount < 2)
            {
                //la nouvelle textbox et sa bordure
                WatermarkTextBox newTextBox = new WatermarkTextBox
                {
                    Background = Brushes.Transparent,
                    Watermark = "Entrez la source...",
                    BorderThickness = new Thickness(0),
                    VerticalContentAlignment = VerticalAlignment.Center,
                    Width = 205,
                    Height = 24,
                    MaxLength = 50,
                };

                sourcesTextBoxes.Add(newTextBox);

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
                    Margin = new Thickness(22, 0, 10, 3),
                    Child = newTextBox,
                    Effect = new DropShadowEffect 
                    {
                        Color = Colors.Black,
                        Opacity = 0.15,
                        BlurRadius = 10,
                        ShadowDepth = 0,
                        Direction = 270
                    }
                };

                StackPanel textBoxPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                };

                textBoxPanel.Children.Add(newBorder);

                //le bouton pour enlever la textbox
                Button removeButton = new Button
                {
                    Width = 15,
                    Height = 15,
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(0),
                    Background = new SolidColorBrush(Color.FromRgb(0,112,192)),
                    Foreground = Brushes.White,
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Content = "-",
                    VerticalContentAlignment = VerticalAlignment.Center,
                    HorizontalContentAlignment = HorizontalAlignment.Center
                };

                // Changer la couleur lors du over
                removeButton.MouseEnter += (s, args) =>
                {
                    //la couleur ne change pas ?????
                    removeButton.Background = new SolidColorBrush(Color.FromRgb(0, 90, 158)); // hexa : #005a9e
                    Mouse.OverrideCursor = Cursors.Hand; 
                };

                removeButton.MouseLeave += (s, args) =>
                {
                    removeButton.Background = new SolidColorBrush(Color.FromRgb(0, 112, 192)); //hexa : # 0070c0 = RGB : 0, 112, 192
                    Mouse.OverrideCursor = null;
                };

                //l'action du clic du bouton pour supprimer
                removeButton.Click += (s, args) =>
                {
                    SourceStackPanel.Children.Remove(textBoxPanel);
                    sourcesTextBoxes.Remove(newTextBox);
                    textBoxCount--;
                    ((Button)sender).IsEnabled = true;
                    ((Button)sender).Opacity = 1;
                };

                textBoxPanel.Children.Add(removeButton);
                SourceStackPanel.Children.Add(textBoxPanel);
                textBoxCount++;
            }

            if (textBoxCount >= 2)
            {
                ((Button)sender).IsEnabled = false;
                ((Button)sender).Opacity = 0.5;
            }
        }


        private async void BoutonAjouterClick(object sender, RoutedEventArgs e)
        {
            //permet d'avoir le numéro de téléphone sans espace (le formatage dans la page rajoute des espaces)
            string telephoneSansEspaces = TelephoneTextBox.Text.Replace(" ", "");
            prospectVueModel.telephone = telephoneSansEspaces;
            
            //vérifie chaque textbox
            if (string.IsNullOrWhiteSpace(NomTextBox.Text) || string.IsNullOrWhiteSpace(PrenomTextBox.Text) || string.IsNullOrWhiteSpace(TelephoneTextBox.Text) || sourcesTextBoxes.Any(tb => string.IsNullOrWhiteSpace(tb.Text)))
            {
                System.Windows.MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs manquants", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else if(TelephoneTextBox.Text.Length < 10)
            {
                System.Windows.MessageBox.Show("Le téléphone n'est pas valide, il doit contenir 10 caractères.", "Téléphone invalide", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {          
                RecupererSources(this.prospectVueModel);
                if (vueModel.listeProspects != null)
                {
                    ///récupère premier prospect qui a son téléphone égal au téléphone rentré
                    ProspectVM? prospectvm = vueModel.listeProspects.FirstOrDefault(model => model.telephone == TelephoneTextBox.Text);
                    if (prospectvm != null)
                    {
                        // confirmation par l'utilisateur
                        MessageBoxResult result = System.Windows.MessageBox.Show("Ce prospect existe déjà. Voulez vous lui rajouter comme nouvelle source " + SourceTextBox.Text + " ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (result == MessageBoxResult.No)
                        {
                            return;
                        }
                        await vueModel.AjouterSourceProspect(this.prospectVueModel);
                    }
                    else
                    {
                        await vueModel.AjouterProspect(this.prospectVueModel);
                        System.Windows.MessageBox.Show("Le prospect " + NomTextBox.Text + " " + PrenomTextBox.Text + " a été ajouté.", "Prospect ajouté", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    this.Close();
                }     
            }
        }

        private void RecupererSources(ProspectVM prospectVM)
        {
            foreach (WatermarkTextBox TextBoxSource in sourcesTextBoxes) {

                prospectVM.sources.Add(TextBoxSource.Text);
            }
        }

        private void BoutonAnnulerClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
