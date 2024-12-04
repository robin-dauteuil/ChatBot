using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Exceptions
{
    /// <summary>
    /// Exception levée lors d'une erreur au niveau de l'arbre.
    /// </summary>
    /// <param name="message"></param>
    public class ExceptionArbre(string message) : Exception(message)
    {
    }
}
