namespace Serveur.Model.Prospects
{
    /// <summary>
    /// Interface pour la suppression des prospects dans la base de données.
    /// </summary>
    public interface ISupprimerProspectDAO
    {
        /// <summary>
        /// Supprime un invité
        /// </summary>
        /// <param name="id">id de l'invité à supprimer</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public Task<bool> SupprimerProspect(int id);

        /// <summary>
        /// Supprime une liste de prospects en fonction de leurs IDs.
        /// </summary>
        /// <param name="ids">Liste des IDs des prospects à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public Task<bool> SupprimerListProspects(List<int> ids);
    }
}
