using Serveur.Data;

namespace Serveur.Model.Prospects
{
    public class ProspectManager
    {

        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private ProspectManager instance;

        private IProspectDAOServeur prospectDAO;
        private ISourceDAO sourceDAO;


        public ProspectManager()
        {
            prospectDAO = new ProspectDAO();
            sourceDAO = new SourceDAO();
        }

        /// <summary>
        /// Permet de changer le DAO utilisé par le manager pour les tests unitaires
        /// </summary>
        /// <param name="mockDAO"></param>
        public void SetProspectDAO(IProspectDAOServeur mockDAO)
        {
            prospectDAO = mockDAO;
        }

        /// <summary>
        /// Renvoie la liste de tous les prospects
        /// </summary>
        /// <returns>Liste de tous les prospects</returns>
        public async Task<IEnumerable<Prospect>> RecupererTousProspects()
        {
            return await prospectDAO.RécupererTousProspects();
        }


        /// <summary>
        /// Retourne un booléen traduisant le succès ou l'échec de la suppression d'un invité
        /// </summary>
        /// <param name="id">id de l'invité à supprimer</param>
        /// <returns></returns>
        public async Task<ApiReponse> AjouterListeNoireProspect(int id)
        {
            return await prospectDAO.AjouterListeNoireProspect(id);
        }

        public async Task<bool> SupprimerProspects(int id)
        {
            return await prospectDAO.SupprimerProspect(id);
        }

        public async Task<bool> SupprimerListProspects(List<int> ids)
        {
            return await prospectDAO.SupprimerListProspects(ids);
        }

        /// <summary>
        /// Modifie un prospect existant.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>True si la modification a réussi, False sinon.</returns>
        public async Task<ApiReponse> ModifierProspect(Prospect prospect)
        {
            ApiReponse apiReponse = await Task.Run(() => prospectDAO.ModifierProspect(prospect));
            return apiReponse;
        }

        /// <summary>
        /// Récupère la liste des sources associées à un prospect.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Une liste de chaînes de caractères contenant les noms des sources.</returns>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> res = await Task.Run(() => sourceDAO.RecupererSourcesDeProspect(id));
            return res;
        }

        public async Task<ApiReponse> ImporterProspectsCSV(List<Prospect> prospects)
        {
            return await prospectDAO.ImporterProspectsCSV(prospects);
        }

        public async Task<bool> AjouterProspect(Prospect? prospect)
        {
            return await prospectDAO.AjouterProspect(prospect);
        }

        public async Task<bool> SupprimerProspect(int id)
        {
            return await prospectDAO.SupprimerProspect(id);
        }

        public async Task<ApiReponse> RetirerListeNoireProspect(string numTel)
        {
            return await prospectDAO.RetirerListeNoireProspect(numTel);
        }

        public async Task<ApiReponse> RécupererToutesSources()
        {
            return await sourceDAO.RécupererToutesSources();
        }
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            return await prospectDAO.AjouterSourceProspect(prospect);
        }

    }
}
