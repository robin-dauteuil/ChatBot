using Client.Vue.Conversationss;
using Client.Vue.Paramètres;
using Client.Vue.Prospectss;
using Client.Vue.Scenarioss;
using Client.VueModel.Prospectss;
using Client.VueModel.Scenarioss;
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Xceed.Wpf.Toolkit.Primitives;

namespace Client.Vue
{

    /// <summary>
    /// Fabrique utilisant un dictionnaire pour mapper les headers du menu à leurs pages correspondantes.
    /// </summary>
    public class PageMenuFactory
    {
        private static readonly Dictionary<string, Func<Frame, ProspectsVM, ScenariosVM, Page>> _pageMap
        = new Dictionary<string, Func<Frame, ProspectsVM, ScenariosVM, Page>>()
        {
            { "Accueil", (frame, prospectsVM, scenariosVM) => new PageAccueil(frame,prospectsVM) },
            { "Prospects", (frame, prospectsVM, scenariosVM) => new PageListeProspects(frame, prospectsVM) },
            { "Scénarios", (frame, prospectsVM, scenariosVM) => new PageListeScenarios(frame, scenariosVM) },
            { "Conversations", (frame, prospectsVM, scenariosVM) => new PageListeConversations(frame, prospectsVM) },
            { "Paramètres", (frame, prospectsVM, scenariosVM) => new PageParametre(frame) }
        };

        /// <summary>
        /// Crée une page en fonction du header donné.
        /// </summary>
        /// <param name="header">Le header correspondant à une page.</param>
        /// <param name="contentFrame">Le Frame pour la navigation.</param>
        /// <param name="prospectsVM">Le ViewModel des prospects.</param>
        /// <param name="scenariosVM">Le ViewModel des scénarios.</param>
        /// <returns>Une instance de la page correspondante.</returns>
        /// exception cref="ArgumentException">Levée si le header ne correspond à aucune page.</exception>
        public static Page CreatePage(string header, Frame contentFrame, ProspectsVM prospectsVM, ScenariosVM scenariosVM)
        {
            if (_pageMap.TryGetValue(header, out var pageFactory))
            {
                return pageFactory(contentFrame, prospectsVM, scenariosVM);
            }

            throw new ArgumentException($"Aucune page n'est associée au header '{header}'.", nameof(header));
        }
    }

}
