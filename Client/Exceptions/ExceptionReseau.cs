using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Exceptions
{
    /// <summary>
    /// Exception levée lors d'une erreur d'accès au serveur.
    /// </summary>
    public class ExceptionReseau(string message) : Exception(message)
    {
    }
}
