using Serveur.Data;

namespace Serveur.Model.Prospects
{
    /// <summary>
    /// Interface pour la gestion des imports de prospects dans la base de données.
    /// </summary>
    public interface IImpoterProspectDAO
    {

        /// <summary>
        /// Importe une liste de prospects dans la base de données.
        /// </summary>
        /// <param name="prospects">La liste des prospects à importer.</param>
        /// <returns>True si l'importation a réussi, False sinon.</returns>
        public Task<ApiReponse> ImporterProspectsCSV(List<Prospect> prospects);
    }
}
