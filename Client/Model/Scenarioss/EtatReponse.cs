using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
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
