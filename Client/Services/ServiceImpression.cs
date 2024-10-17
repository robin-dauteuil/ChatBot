using System.Printing;
using System.Windows.Controls;
using System.Windows.Media;

namespace Client.Services
{
    public static class ServiceImpression
    {
        public static void Imprimer(Visual elementToPrint, string description)
        {
            using (var printServer = new LocalPrintServer())
            {
                var dialog = new PrintDialog();
                //Trouver l'imprimante
                var qs = printServer.GetPrintQueues();
                var queue = qs.FirstOrDefault(q => q.Name.Contains("PDF"));
                if (queue != null)
                {
                    dialog.PrintTicket.PageOrientation = PageOrientation.Portrait;
                    dialog.PrintQueue = queue;
                    dialog.PrintVisual(elementToPrint, description);
                }
            }
        }
    }
}
