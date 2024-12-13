using Client.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using Xceed.Wpf.Toolkit;
using MessageBox = HandyControl.Controls.MessageBox;
using HandyControl.Data;
using System.Windows.Media.Imaging;
using Client.Exceptions;
using Client.Model.Prospectss;
using Client.VueModel.Prospectss;
using Client.Reseau;

namespace Client.Vue.Prospectss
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
        private bool numTelIdentique;

        private bool modificationEffectue;
        public bool ModificationEffectue { get { return modificationEffectue; } }
        public event EventHandler ProspectModifie;



        public FenetreModificationProspect(ProspectsVM prospectsvm, ProspectVM prospectvm, bool NumTelIdentique = false)
        {
            InitializeComponent();
            this.ResizeMode = ResizeMode.NoResize;
            this.Icon = new BitmapImage(new Uri("pack://application:,,,/Ressources/logo.ico"));


            prospectsVM = prospectsvm; //liste de prospects pour mettre à jour la liste (si modification)
            prospectVM = prospectvm; // ProspectVM du model a modifier

            prospectEtatInitial = prospectVM.model; // Pour vérifier si des modifications ont été faites
            prospectAModifier = prospectVM.model; // Prospect à modifier avec les nouvelles données
            TelephoneTextBox.IsReadOnly = NumTelIdentique; // Empêcher la modification du numéro de téléphone
            if (TelephoneTextBox.IsReadOnly)
            {
                TelephoneTextBox.Background = Brushes.LightGray;
            }
            //Préremplissage des TextBox avec les données du prospect
            NomTextBox.Text = prospectAModifier.nom;
            PrenomTextBox.Text = prospectAModifier.prenom;
            TelephoneTextBox.Text = prospectAModifier.telephone;
            MailTextBox.Text = prospectAModifier.mail;
            AdresseTextBox.Text = prospectAModifier.adresse;
            CodePostaleTextBox.Text = prospectAModifier.codePostal;


            //Initialisation info textbox des sources
            maxSources = 3; //Nombre maximum de textbox

            Loaded += InitialisationSourcesTextBox;
        }

        /// <summary>
        /// Initialise les TextBox pour les sources du prospect.
        /// </summary>
        private async void InitialisationSourcesTextBox(object sender, RoutedEventArgs e)
        {
            try
            {
                sources = (await prospectsVM.RecupererSourcesDeProspect(prospectVM.idProspect));
                textBoxCount = 0; // Initialiser textBoxCount à 0 car il n'y a plus de TextBox statique

                // Ajouter les sources dynamiquement
                foreach (string source in sources)
                {
                    AddSourceTextBox(source);
                }

            }
            catch (ExceptionReseau ex)
            {
                MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Permet de vérifier si l'entrée dans la textbox est bien un chiffre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TelephoneTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        /// <summary>
        /// Valide et enregistre les modifications du prospect.
        /// </summary>
        private async void Button_ModifierProspect(object sender, RoutedEventArgs e)
        {
            ProspectModifie?.Invoke(this, EventArgs.Empty);
            //permet d'avoir le numéro de téléphone sans espace (le formatage dans la page rajoute des espaces)
            string telephoneSansEspaces = TelephoneTextBox.Text.Replace(" ", "");
            prospectAModifier.telephone = telephoneSansEspaces;
            // Verifier si tous les champs sont rempli
            if (string.IsNullOrWhiteSpace(NomTextBox.Text) || string.IsNullOrWhiteSpace(PrenomTextBox.Text) || string.IsNullOrWhiteSpace(TelephoneTextBox.Text))
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = Ressources.Strings.champIncomplet,
                    Caption = Ressources.Strings.attention,
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });
                return;
            }
            else if (telephoneSansEspaces.Length < 10)
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = Ressources.Strings.erreurMinTel10,
                    Caption = Ressources.Strings.attention,
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });
                return;
            }

            // Vérifier si au moins une source est présente
            if (SourceStackPanel.Children.Count <= 1) // 1 car le premier élément est le stackpanel contenant le label et le bouton
            {
                MessageBox.Show(new MessageBoxInfo
                {
                    Message = Ressources.Strings.auMoins1Source,
                    Caption = Ressources.Strings.attention,
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.AccentBrush,
                    IconKey = ResourceToken.WarningGeometry,
                    StyleKey = "MessageBoxCustom"
                });
                return;
            }

            List<string> sources = new List<string>();

            for (int i = 1; i < SourceStackPanel.Children.Count; i++)
            {
                if (SourceStackPanel.Children[i] is StackPanel stackPanel && stackPanel.Children.Count > 0 && stackPanel.Children[0] is Border border && border.Child is WatermarkTextBox textBox)
                {
                    // Vérifier si le champ source est vide
                    if (string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = Ressources.Strings.champIncomplet,
                            Caption = Ressources.Strings.attention,
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.AccentBrush,
                            IconKey = ResourceToken.WarningGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                        return; // Arrêter la modification
                    }
                    sources.Add(textBox.Text);
                }
            }

            // confirmation par l'utilisateur
            MessageBoxResult result = MessageBox.Show(new MessageBoxInfo
            {
                Message = Ressources.Strings.confirmeModif,
                Caption = Ressources.Strings.confirmation,
                Button = MessageBoxButton.YesNo,
                IconBrushKey = ResourceToken.AccentBrush,
                IconKey = ResourceToken.AskGeometry,
                StyleKey = "MessageBoxCustom"

            });
            if (result == MessageBoxResult.Yes)
            {
                prospectAModifier.nom = NomTextBox.Text;
                prospectAModifier.prenom = PrenomTextBox.Text;
                prospectAModifier.mail = MailTextBox.Text;
                prospectAModifier.adresse = AdresseTextBox.Text;
                prospectAModifier.codePostal = CodePostaleTextBox.Text;

                bool success = false;
                prospectAModifier.sources = sources;
                if (prospectsVM.listeProspects.Any(prospect => prospect.telephone == prospectAModifier.telephone && prospect.idProspect != prospectAModifier.idProspect))
                {
                    MessageBox.Show(new MessageBoxInfo
                    {
                        Message = Ressources.Strings.erreurNumTelUtilise,
                        Caption = Ressources.Strings.erreur,
                        Button = MessageBoxButton.OK,
                        IconBrushKey = ResourceToken.AccentBrush,
                        IconKey = ResourceToken.ErrorGeometry,
                        StyleKey = "MessageBoxCustom"
                    });
                    return;
                }
                else
                {
                    ApiReponse apiReponse = new ApiReponse();
                    try
                    {
                        apiReponse = await prospectsVM.ModifierProspect(prospectVM);
                        if (apiReponse.Success == 0)
                        {
                            success = true;
                        }
                    }
                    catch (ExceptionReseau ex)
                    {
                        MessageBox.Show(ex.Message, "Erreur réseau", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    // Afficher un message de succès ou d'erreur
                    if (success)
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = apiReponse.Message,
                            Caption = "Succès",
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.SuccessBrush,
                            IconKey = ResourceToken.SuccessGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                        modificationEffectue = true;
                    }
                    else
                    {
                        MessageBox.Show(new MessageBoxInfo
                        {
                            Message = Ressources.Strings.erreurModifProspect,
                            Caption = Ressources.Strings.erreur,
                            Button = MessageBoxButton.OK,
                            IconBrushKey = ResourceToken.AccentBrush,
                            IconKey = ResourceToken.ErrorGeometry,
                            StyleKey = "MessageBoxCustom"
                        });
                        modificationEffectue = false;
                    }
                    this.Close();
                }

            
            }
        }

        /// <summary>
        /// Ferme la fenêtre sans enregistrer les modifications.
        /// </summary>
        private void Button_Annuler(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Ajoute une nouvelle TextBox pour saisir une source.
        ////// </summary>
        private void AddSourceButton(object sender, RoutedEventArgs e)
        {
            AddSourceTextBox();
        }

        /// <summary>
        /// Crée et ajoute une nouvelle TextBox pour une source.
        /// </summary>
        private void AddSourceTextBox(string sourceText = "")
        {
            if (textBoxCount < maxSources)
            {
                //la nouvelle textbox et sa bordure
                WatermarkTextBox newTextBox = new WatermarkTextBox
                {
                    Watermark = Ressources.Strings.entrezSource,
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
                    Background = new SolidColorBrush(Color.FromRgb(0, 112, 192)), // Bleu
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    Foreground = Brushes.White,
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Content = "-",
                    VerticalContentAlignment = VerticalAlignment.Center,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    Padding = new Thickness(0),
                    Cursor = Cursors.Hand
                };
                Panel.SetZIndex(removeButton, 100);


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

                newTextBox.Text = sourceText; // Initialiser le texte si fourni
            }

            if (textBoxCount >= 3)
            {
                ((Button)ButtonAddSource).IsEnabled = false;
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
    }
}