using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Model.Scenarios
{
    /// <summary>
    /// Enumération des états de réponse possibles pour une question.
    /// </summary>
    public enum EtatReponse
    {
        [Description("Neutre")]
        NEUTRE,
        [Description("Accord")]
        ACCORD,
        [Description("Refus")]
        REFUS
    }
}
