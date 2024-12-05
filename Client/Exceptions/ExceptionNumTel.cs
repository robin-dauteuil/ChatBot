using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Exceptions
{
    /// <summary>
    /// Exception levée lorsqu'un numéro de téléphone est considéré comme invalide.
    /// </summary>
    public class ExceptionNumTel : Exception
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ExceptionNumTel"/>.
        /// </summary>
        /// <param name="message">Message détaillant la raison de l'exception.</param>
        public ExceptionNumTel(string message) : base(message)
        {
        }
    }
}
