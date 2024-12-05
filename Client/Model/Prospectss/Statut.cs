using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Client.Model.Prospectss
{
    public enum Statut
    {
        [Description("Non contacté")]
        NON_CONTACTE,
        [Description("En cours")]
        EN_COURS,
        [Description("Accepté")]
        ACCEPTE,
        [Description("Refusé")]
        REFUSE,
        [Description("Liste noire")]
        LISTE_NOIRE
    }
}
