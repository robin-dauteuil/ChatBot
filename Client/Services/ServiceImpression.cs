using System.Printing;
using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;

namespace Client.Services
{
    /// <summary>
    /// Logique d'impression
    /// </summary>
    public static class ServiceImpression
    {
        /// <summary>
        /// Imprime l'élement donné sous forme de fichier PDF
        /// </summary>
        /// <param name="elementAImprimer"></param>
        /// <param name="description"></param>
        public static void Imprimer(Grid elementAImprimer, string description)
        {
            using (var printServer = new LocalPrintServer())
            {
                var dialog = new PrintDialog();
                //Trouver l'imprimante
                var qs = printServer.GetPrintQueues();
                var queue = qs.FirstOrDefault(q => q.Name.Contains("PDF"));
                if (queue != null)
                {
                    dialog.PrintQueue = queue;
                    elementAImprimer.Width = 285;
                    elementAImprimer.Height = 285 * 16/9;
                    elementAImprimer.Margin = new Thickness(0d);

                    //Retirer les boutons 
                    for(int i = elementAImprimer.Children.Count - 1; i >= 0; i--)
                    {
                        if (elementAImprimer.Children[i] is Button btn)
                        {
                            elementAImprimer.Children.Remove(btn);
                        }
                        else if (elementAImprimer.Children[i] is TextBlock tb)
                        {
                            if (tb.Text.StartsWith("Import"))
                            {
                                tb.VerticalAlignment = VerticalAlignment.Top;
                                tb.HorizontalAlignment = HorizontalAlignment.Left;
                            }
                        }
                    }

                    dialog.PrintVisual(elementAImprimer, description);
                }
            }
        }
    }
}
