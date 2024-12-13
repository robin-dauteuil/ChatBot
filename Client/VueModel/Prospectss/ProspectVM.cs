using Client.Model.Campagness;
using Client.Model.Conversationss;
using Client.Model.Prospectss;
using Client.Reseau;
using Client.VueModel.Conversationss;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Media;

namespace Client.VueModel.Prospectss
{
    /// <summary>
    /// Vue-modèle d'un prospect.
    /// </summary>
    public class ProspectVM : Notificateur
    {
        private Prospect _model;
        private List<ConversationVM> conversations;
        private bool estSelectionne;


        /// <summary>
        /// Modèle sous-jacent du prospect.
        /// </summary>
        public Prospect model { get { return _model; } }

        /// <summary>
        /// Identifiant unique du prospect.
        /// </summary>
        public int idProspect
        {
            get { return _model.idProspect; }
            set { _model.idProspect = value; Notifier(); }
        }

        /// <summary>
        /// Nom de famille du prospect.
        /// </summary>
        public string nom
        {
            get { return _model.nom; }
            set { _model.nom = value; Notifier(); }
        }

        /// <summary>
        /// Prénom du prospect.
        /// </summary>
        public string prenom
        {
            get { return _model.prenom; }
            set { _model.prenom = value; Notifier(); }
        }

        /// <summary>
        /// Nom complet du prospect (Prénom + Nom).
        /// </summary>
        public string nomComplet
        {
            get { return $"{_model.prenom} {_model.nom}"; }
        }

        /// <summary>
        /// Numéro de téléphone du prospect.
        /// </summary>
        public string telephone
        {
            get { return _model.telephone; }
            set { _model.telephone = value; Notifier(); }
        }

        /// <summary>
        /// Numéro de téléphone formaté pour une meilleure lisibilité.
        /// </summary>
        public string telephoneFormate
        {
            get
            {
                string res = telephone;
                if (telephone.Length == 10)
                {
                    res = string.Format("{0} {1} {2} {3} {4}",
                                         telephone.Substring(0, 2),
                                         telephone.Substring(2, 2),
                                         telephone.Substring(4, 2),
                                         telephone.Substring(6, 2),
                                         telephone.Substring(8, 2));
                }
                else if (telephone.StartsWith("+"))
                {
                    res = string.Format("0{0} {1} {2} {3} {4}",
                                         telephone.Substring(3, 1),
                                         telephone.Substring(4, 2),
                                         telephone.Substring(6, 2),
                                         telephone.Substring(8, 2),
                                         telephone.Substring(10, 2));
                }
                return res;
            }
        }

        /// <summary>
        /// Date d'importation du prospect.
        /// </summary>
        public DateTime? dateImport
        {
            get { return _model.dateImport; }
            set { _model.dateImport = value; Notifier(); }
        }

        /// <summary>
        /// Date d'importation formatée en chaîne (jour/mois/année heure:minute:seconde).
        /// </summary>
        public string? dateImportFormatee
        {
            get { return dateImport?.ToString("dd/MM/yyyy HH:mm:ss"); }
        }

        /// <summary>
        /// Adresse du prospect.
        /// </summary>
        public string adresse
        {
            get { return _model.adresse; }
            set { _model.adresse = value; Notifier(); }
        }

        /// <summary>
        /// Code postal du prospect.
        /// </summary>
        public string codePostal
        {
            get { return _model.codePostal; }
            set { _model.codePostal = value; Notifier(); }
        }

        /// <summary>
        /// Adresse e-mail du prospect.
        /// </summary>
        public string mail
        {
            get { return _model.mail; }
            set { _model.mail = value; Notifier(); }
        }

        /// <summary>
        /// Statut actuel du prospect (exemple : Non contacté, En cours).
        /// </summary>
        public Statut statut
        {
            get { return _model.statut; }
            set { _model.statut = value; Notifier(); }
        }

        /// <summary>
        /// Liste des sources associées au prospect.
        /// </summary>
        public List<string> sources
        {
            get { return _model.sources; }
            set { _model.sources = value; Notifier(); }
        }

        /// <summary>
        /// Liste des sources formatée sous forme de chaîne (séparée par des virgules).
        /// </summary>
        public string sourcesFormatees
        {
            get
            {
                return string.Join(", ", sources);
            }
        }

        /// <summary>
        /// Indique si le prospect est sélectionné dans l'interface utilisateur.
        /// </summary>
        public bool EstSelectionne
        {
            get => estSelectionne;
            set
            {
                estSelectionne = value;
                Notifier();
            }
        }


        /// <summary>
        /// Liste des conversations associées au prospect.
        /// </summary>
        public List<ConversationVM> Conversations
        {
            get => conversations;
            set
            {
                conversations = value;
                Notifier(nameof(Conversations));
            }
        }
        /// <summary>
        /// Conversation en cours avec le prospect.
        /// </summary>
        public ConversationVM conversationEnCours
        {
            get
            {
                if(Conversations == null) return null;
                ConversationVM conversationVM = Conversations.Find(c => c.etat == EtatConversation.EnCours);
                return conversationVM;
            }
        }


        /// <summary>
        /// Dernier message de la conversation en cours.
        /// </summary>
        public QuestionVM dernierMessage
        {
            get
            {
                return conversationEnCours?.questionActuelle;
            }
        }


        /// <summary>
        /// Date du dernier message de la conversation en cours.
        /// </summary>
        public string campagne
        {
            get
            {
                return conversationEnCours.model.campagne.nom;
            }
        }

        /// <summary>
        /// Date du dernier message de la conversation en cours.
        /// </summary>
        public string StatutMessage { get; private set; }

      
        public Brush StatutBrush { get; private set; }
        public Brush StatutContrasteBrush { get; private set; }

        private void SetStatut()
        {
            switch (_model.statut)
            {
                case Statut.EN_COURS:
                    StatutMessage = "En cours";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#A66300");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#f4d484");
                    break;

                case Statut.ACCEPTE:
                    StatutMessage = "Accepté";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#338206");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#338206");
                    break;

                case Statut.REFUSE:
                    StatutMessage = "Refusé";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#CF2407");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#ea8888");
                    break;

                case Statut.NON_CONTACTE:
                default:
                    StatutMessage = "Non contacté";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#4A4A4A");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#d8d8d8");
                    break;
            }
        }

        /// <summary>
        /// Constructeur prenant un modèle de prospect.
        /// </summary>
        /// <param name="model">Modèle sous-jacent du prospect.</param>
        public ProspectVM(Prospect model)
        {
            _model = model;
            conversations = new List<ConversationVM>(_model.conversations.Select(c => new ConversationVM(c)));
            
            _model.PropertyChanged += Model_PropertyChanged;
            SetStatut();
        }

        /// <summary>
        /// Constructeur par défaut, initialise un prospect avec des valeurs par défaut.
        /// </summary>
        public ProspectVM()
        {
            _model = new Prospect(0, "", "", "", DateTime.Now, "", "", "", Statut.NON_CONTACTE);
            _model.PropertyChanged += Model_PropertyChanged;
        }

        /// <summary>
        /// Copie les valeurs d'un autre VueModèle de prospect.
        /// </summary>
        /// <param name="copy">VueModèle source pour copier les données.</param>
        public void copy(ProspectVM copy)
        {
            // Implémentez cette méthode si nécessaire.
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != null) Notifier(e.PropertyName);
        }

    }
}
