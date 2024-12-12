namespace Serveur.Model.Prospects.ExceptionProspect
{
    /// <summary>
    /// Exception personnalisée levée lorsque le prospect recherché n'a pas été trouvé.
    /// </summary>
    /// <remarks>
    /// Cette exception est utile pour signaler qu'une tentative de récupération d'un prospect par une clé unique,
    /// comme un email, un numéro de téléphone ou un identifiant, a échoué.
    /// </remarks>
    public class ExceptionProspectNonTrouve : Exception
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ExceptionProspectNonTrouve"/>.
        /// </summary>
        public ExceptionProspectNonTrouve()
            : base(Ressources.StringsServeur.prosprectNonTrouve)
        {
        }

        
    }

}
