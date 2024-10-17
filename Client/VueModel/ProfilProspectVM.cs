using GalaSoft.MvvmLight.Command;
using Model;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;
using Syncfusion.Pdf;
using System.Globalization;
using System.IO;
using System.Windows.Input;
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

        public ICommand ImprimerCommande { get => new RelayCommand(ImprimerProfil); }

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

        private void ImprimerProfil()
        {
            WordDocument wordDocument = new WordDocument();

            WParagraphStyle style = wordDocument.AddParagraphStyle("Normal") as WParagraphStyle;
            style.CharacterFormat.FontName = "SegoeUI";
            style.CharacterFormat.FontSize = 16f;
            style.ParagraphFormat.HorizontalAlignment = HorizontalAlignment.Left;

            style = wordDocument.AddParagraphStyle("Titre") as WParagraphStyle;
            style.CharacterFormat.FontName = "SegoeUI";
            style.CharacterFormat.FontSize = 20f;
            style.ParagraphFormat.HorizontalAlignment = HorizontalAlignment.Center;

            style = wordDocument.AddParagraphStyle("Icone") as WParagraphStyle;
            style.CharacterFormat.FontName = "SegoeMDL2Assets";
            style.CharacterFormat.FontSize = 24f;

            IWSection section = wordDocument.AddSection();

            IWParagraph paragraph = section.AddParagraph();
            paragraph.ApplyStyle("Icone");
            paragraph.AppendText("\uE77B");

            paragraph = section.AddParagraph();
            paragraph.ApplyStyle("Titre");
            paragraph.AppendText(prospect.nomComplet);




            //Impression
            DocToPDFConverter converter = new DocToPDFConverter();
            PdfDocument pdfDocument = converter.ConvertToPDF(wordDocument);
            converter.Dispose();
            wordDocument.Dispose();

            //Save the document into stream.
            MemoryStream stream = new MemoryStream();
            pdfDocument.Save(stream);
            //Close the documents.
            pdfDocument.Close(true);

        }
    }
}
