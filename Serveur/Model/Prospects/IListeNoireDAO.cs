using Serveur.Data;

namespace Serveur.Model.Prospects
{
    /// <summary>
    /// Interface pour la gestion des interactions avec la liste noire des prospects.   
    /// </summary>
    public interface IListeNoireDAO
    {

        /// <summary>
        /// Ajoute de la liste noire (données hashé et chiffrer) un prospect
        /// </summary>
        /// <param name="id">id du prospect a mettre sous liste noire</param>
        /// <returns>Si cela à fonctionner ou pas en bool</returns>
        public Task<ApiReponse> AjouterListeNoireProspect(int id);

        /// <summary>
        /// Enlève de la liste noire (données hashé et chiffrer) un prospect
        /// </summary>
        /// <param name="numTel">son numéro de téléphone comme clé de chiffrement</param>
        /// <returns>Si cela à fonctionner ou pas en bool</returns>
        public Task<ApiReponse> RetirerListeNoireProspect(string numTel);

    }
}
