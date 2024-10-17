using Model;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Media;

namespace Client.VueModel
{
    /// <summary>
    /// Vue-modèle de la page profil prospect
    /// </summary>
    internal class ProfilProspectVM
    {
        private readonly ProspectVM prospect;

        /// <summary>
        /// Prospect
        /// </summary>
        public ProspectVM Prospect => prospect;
        
        /// <summary>
        /// Couleur de contraste du panneau de statut
        /// </summary>
        public Brush StatutContrasteBrush { get; private set; }

        /// <summary>
        /// Couleur de fond du panneau de statut
        /// </summary>
        public Brush StatutBrush { get; private set; }

        /// <summary>
        /// Message de la date d'import
        /// </summary>
        public String DateImportMessage { get; private set; }

        /// <summary>
        /// Message du panneau de statut
        /// </summary>
        public String StatutMessage { get; private set; }

        /// <summary>
        /// Date du dernier message envoyé
        /// </summary>
        public String DernierEnvoi { get; private set; }

        /// <summary>
        /// Date du dernier message reçu
        /// </summary>
        public String DernierRecu { get; private set; }



        /// <summary>
        /// Crée une instance de la classe ProfilProspectVM
        /// </summary>
        /// <param name="prospect"> prospect </param>
        public ProfilProspectVM(ProspectVM prospect)
        {
            this.prospect = prospect;

            SetProperties();
        }

        private void SetProperties()
        {
            SetStatut();
            SetInfosProspect();
            SetInfosBien();
        }

        private void SetInfosBien()
        {
            //wip
        }

        private void SetInfosProspect()
        {
            DateImportMessage = "Importé le "
                + prospect.dateImport.ToString("dd/MM/yyyy", CultureInfo.InstalledUICulture)
                + " à "
                + prospect.dateImport.ToString("t", CultureInfo.InstalledUICulture);
            
            //temp
            DernierEnvoi = "-";
            DernierRecu = "-";
        }

        private void SetStatut()
        {
            switch (prospect.statut)
            {
                case Statut.EN_COURS:
                    StatutMessage = "En cours";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#fcde9c");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#f7ad0d");
                    break;

                case Statut.ACCEPTE:
                    StatutMessage = "Accepté";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#CCFCBB");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#5BE206");
                    break;

                case Statut.REFUSE:
                    StatutMessage = "Refusé";
                    StatutBrush = (SolidColorBrush) new BrushConverter().ConvertFrom("#FFCDCD");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#fc5121");
                    break;

                case Statut.NON_CONTACTE:
                default:
                    StatutMessage = "Non contacté";
                    StatutBrush = Brushes.LightGray;
                    StatutContrasteBrush = Brushes.Gray;
                    break;
            }
        }
    }
}
