using Client.Model.Prospectss;
using System.Globalization;
using System.Windows.Media;

namespace Client.VueModel.Prospectss
{
    /// <summary>
    /// Vue-modèle de la page profil prospect
    /// </summary>
    internal class ProfilProspectVM
    {
        private readonly ProspectVM prospect;

        /// <summary>
        /// Nom complet du prospect
        /// </summary>
        public string NomComplet { get; private set; }

        /// <summary>
        /// Sources du prospect
        /// </summary>
        public string SourcesFormatees { get; private set; }

        /// <summary>
        /// mail du prospect
        /// </summary>
        public string Mail { get; private set; }

        /// <summary>
        /// Telephone du prospect
        /// </summary>
        public string TelephoneFormate { get; private set; }

        /// <summary>
        /// Adresse du prospect
        /// </summary>
        public string Adresse { get; private set; }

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
        public string DateImportMessage { get; private set; }

        /// <summary>
        /// Message du panneau de statut
        /// </summary>
        public string StatutMessage { get; private set; }

        /// <summary>
        /// Date du dernier message envoyé
        /// </summary>
        public string DernierEnvoi { get; private set; }

        /// <summary>
        /// Date du dernier message reçu
        /// </summary>
        public string DernierRecu { get; private set; }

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
        }

        private void SetInfosProspect()
        {
            NomComplet = string.IsNullOrEmpty(prospect.nomComplet) ? "-" : prospect.nomComplet;

            SourcesFormatees = string.IsNullOrEmpty(prospect.sourcesFormatees) ? "-" : prospect.sourcesFormatees;

            Mail = string.IsNullOrEmpty(prospect.mail) ? "-" : prospect.mail;

            TelephoneFormate = string.IsNullOrEmpty(prospect.telephoneFormate) ? "-" : prospect.telephoneFormate;

            Adresse = (string.IsNullOrWhiteSpace(prospect.codePostal) && string.IsNullOrWhiteSpace(prospect.adresse)) ? "-" :
                (
                    prospect.adresse +
                    (string.IsNullOrWhiteSpace(prospect.codePostal) || string.IsNullOrWhiteSpace(prospect.adresse) ? "" : ", ") +
                    prospect.codePostal
                );

            DateImportMessage = (prospect.dateImport is null) ? "-" :
                (
                    "Importé le "
                    + prospect.dateImport?.ToString("dd/MM/yyyy", CultureInfo.InstalledUICulture)
                    + " à "
                    + prospect.dateImport?.ToString("t", CultureInfo.InstalledUICulture)
                );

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
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#FEF8EA");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#A66300");
                    break;

                case Statut.ACCEPTE:
                    StatutMessage = "Accepté";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#DFFFE0");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#338206");
                    break;

                case Statut.REFUSE:
                    StatutMessage = "Refusé";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#FFE5E5");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#CF2407");
                    break;

                case Statut.NON_CONTACTE:
                default:
                    StatutMessage = "Non contacté";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#d8d8d8");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#4A4A4A");
                    break;
            }
        }
    }
}
