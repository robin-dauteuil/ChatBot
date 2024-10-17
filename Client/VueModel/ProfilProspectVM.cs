using Model;
using System.Globalization;
using System.Windows.Controls;
using System.Windows.Media;

namespace Client.VueModel
{
    internal class ProfilProspectVM
    {

        private readonly Frame parent;
        private readonly ProspectVM prospect;

        public Brush StatutContrasteBrush { get; private set; }

        public Brush StatutBrush { get; private set; }

        public String NomComplet { get; private set; }

        public String Telephone { get; private set; }

        public String DateImport { get; private set; }

        public IEnumerable<String> Sources { get; private set; }

        public String DernierEnvoi { get; private set; }

        public String DernierRecu { get; private set; }

        public String StatutStr { get; private set; }



        public ProfilProspectVM(Frame parent, ProspectVM prospect)
        {
            this.parent = parent;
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
            NomComplet = $"{prospect.model.prenom} {prospect.model.nom}";
            Telephone = prospect.model.telephone;
            DateImport = "Importé le "
                + prospect.model.dateImport?.ToString("dd/MM/yyyy", CultureInfo.InstalledUICulture)
                + " à "
                + prospect.model.dateImport?.ToString("t", CultureInfo.InstalledUICulture);
            Sources = prospect.model.sources;
            //temp
            DernierEnvoi = "-";
            DernierRecu = "-";
        }

        private void SetStatut()
        {
            switch (prospect.model.statut)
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
