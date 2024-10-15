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

        public Brush StatutContrasteBrush { get; private set; }

        public Brush StatutBrush { get; private set; }

        public String NomComplet { get; private set; }

        public String Telephone { get; private set; }

        public String DateImport { get; private set; }

        public String Sources { get; private set; }

        public String DernierEnvoi { get; private set; }

        public String DernierRecu { get; private set; }

        public String StatutStr { get; private set; }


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
            NomComplet = $"{prospect.prenom} {prospect.nom}";

            Telephone = prospect.telephone;

            DateImport = "Importé le "
                + prospect.dateImport.ToString("dd/MM/yyyy", CultureInfo.InstalledUICulture)
                + " à "
                + prospect.dateImport.ToString("t", CultureInfo.InstalledUICulture);
            Sources = "";

            int count = prospect.sources.Count;
            for (int i = 0; i < count - 1; i++)
            {
                String source = prospect.sources[i];
                Sources += $"{source}, ";
            }
            Sources += prospect.sources[count - 1];

            //temp
            DernierEnvoi = "-";
            DernierRecu = "-";
        }

        private void SetStatut()
        {
            switch (prospect.statut)
            {
                case Statut.EN_COURS:
                    StatutStr = "En cours";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#fcde9c");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#f7ad0d");
                    break;

                case Statut.ACCEPTE:
                    StatutStr = "Accepté";
                    StatutBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#CCFCBB");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#5BE206");
                    break;

                case Statut.REFUSE:
                    StatutStr = "Refusé";
                    StatutBrush = (SolidColorBrush) new BrushConverter().ConvertFrom("#FFCDCD");
                    StatutContrasteBrush = (SolidColorBrush)new BrushConverter().ConvertFrom("#fc5121");
                    break;

                case Statut.NON_CONTACTE:
                default:
                    StatutStr = "Non contacté";
                    StatutBrush = Brushes.LightGray;
                    StatutContrasteBrush = Brushes.Gray;
                    break;
            }
        }
    }
}
