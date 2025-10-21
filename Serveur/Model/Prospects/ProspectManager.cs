using Serveur.Data;

namespace Serveur.Model.Prospects
{
    /// <summary>
    /// Gestionnaire de prospects utilisant le pattern Singleton.
    /// Cette classe centralise la logique métier associée aux prospects, y compris la gestion de leur récupération, modification, suppression, et leur association avec des sources ou une liste noire.
    /// </summary>
    public class ProspectManager
    {
        private IProspectDAOServeur prospectDAO;
        private ISourceDAO sourceDAO;
        private IImpoterProspectDAO importerDAO;
        private IListeNoireDAO listeNoireDAO;
        private ISupprimerProspectDAO supprimerProspectDAO;


        /// <summary>
        /// Constructeur du gestionnaire de prospects.
        /// </summary>
        /// <param name="prospectDAO"></param>
        /// <param name="importerDAO"></param>
        /// <param name="listeNoireDAO"></param>
        /// <param name="supprimerProspectDAO"></param>
        /// <param name="sourceDAO"></param>
        public ProspectManager(IProspectDAOServeur prospectDAO,IImpoterProspectDAO importerDAO,IListeNoireDAO listeNoireDAO, ISupprimerProspectDAO supprimerProspectDAO,  ISourceDAO sourceDAO)
        {
            this.prospectDAO = prospectDAO ;
            this.sourceDAO = sourceDAO;
            this.importerDAO = importerDAO;
            this.listeNoireDAO = listeNoireDAO;
            this.supprimerProspectDAO = supprimerProspectDAO;
        }

        /// <summary>
        /// Permet de modifier le DAO utilisé par le gestionnaire, utile pour les tests unitaires.
        /// </summary>
        /// <param name="mockDAO">Instance simulée du DAO pour les tests.</param>
        public void SetProspectDAO(IProspectDAOServeur mockDAO)
        {
            prospectDAO = mockDAO;
        }

        /// <summary>
        /// Récupère la liste de tous les prospects.
        /// </summary>
        /// <returns>Une collection de tous les prospects.</returns>
        public async Task<IEnumerable<Prospect>> RecupererTousProspects()
        {
            return await prospectDAO.RécupererTousProspects();
        }

        /// <summary>
        /// Ajoute un prospect à la liste noire.
        /// </summary>
        /// <param name="id">Identifiant du prospect à ajouter à la liste noire.</param>
        /// <returns>Un objet <see cref="ApiReponse"/> contenant le résultat de l'opération.</returns>
        public async Task<ApiReponse> AjouterListeNoireProspect(int id)
        {
            return await listeNoireDAO.AjouterListeNoireProspect(id);
        }

        /// <summary>
        /// Supprime un prospect par son identifiant.
        /// </summary>
        /// <param name="id">Identifiant du prospect à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> SupprimerProspect(int id)
        {
            return await supprimerProspectDAO.SupprimerProspect(id);
        }

        /// <summary>
        /// Supprime une liste de prospects par leurs identifiants.
        /// </summary>
        /// <param name="ids">Liste des identifiants des prospects à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> SupprimerListProspects(List<int> ids)
        {
            return await supprimerProspectDAO.SupprimerListProspects(ids);
        }

        /// <summary>
        /// Modifie les informations d'un prospect existant.
        /// </summary>
        /// <param name="prospect">Objet <see cref="Prospect"/> contenant les nouvelles informations.</param>
        /// <returns>True si la modification a réussi, False sinon.</returns>
        public async Task<ApiReponse> ModifierProspect(Prospect prospect)
        {
            ApiReponse apiReponse = await Task.Run(() => prospectDAO.ModifierProspect(prospect));
            return apiReponse;
        }

        /// <summary>
        /// Récupère la liste des sources associées à un prospect.
        /// </summary>
        /// <param name="id">Identifiant du prospect.</param>
        /// <returns>Une liste de noms de sources associées au prospect.</returns>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> res = await Task.Run(() => sourceDAO.RecupererSourcesDeProspect(id));
            return res;
        }


        /// <summary>
        /// Importe une liste de prospects dans la base de données.
        /// </summary>
        /// <param name="prospects">Liste de prospects à importer.</param>
        /// <returns>True si l'importation a réussi, False sinon.</returns>
        public async Task<ApiReponse> ImporterProspectsCSV(List<Prospect> prospects)
        {
            return await importerDAO.ImporterProspectsCSV(prospects);
        }

        /// <summary>
        /// Ajoute un prospect dans la base de données.
        /// </summary>
        /// <param name="prospect">Le prospect à ajouter.</param>
        /// <returns>True si l'ajout a réussi, False sinon.</returns>
        public async Task<ApiReponse> AjouterProspect(Prospect? prospect)
        {
            return await prospectDAO.AjouterProspect(prospect);
        }

        /// <summary>
        /// Retire un prospect de la liste noire en utilisant son numéro de téléphone.
        /// </summary>
        /// <param name="numTel">Numéro de téléphone du prospect.</param>
        /// <returns>Un objet <see cref="ApiReponse"/> contenant le résultat de l'opération.</returns>
        public async Task<ApiReponse> RetirerListeNoireProspect(string numTel)
        {
            return await listeNoireDAO.RetirerListeNoireProspect(numTel);
        }

        /// <summary>
        /// Récupère la liste de toutes les sources disponibles.
        /// </summary>
        /// <returns>Une liste de chaînes représentant toutes les sources.</returns>
        public async Task<ApiReponse> RécupererToutesSources()
        {
            return await sourceDAO.RécupererToutesSources();
        }

        /// <summary>
        /// Ajoute une source associée à un prospect existant.
        /// </summary>
        /// <param name="prospect">Le prospect auquel ajouter une source.</param>
        /// <returns>True si l'opération a réussi, False sinon.</returns>
        public async Task<bool> AjouterSourceProspect(Prospect prospect)
        {
            return await sourceDAO.AjouterSourceProspect(prospect);
        }

        /// <summary>
        /// Récupère un prospect en utilisant son adresse email.
        /// </summary>
        /// <param name="email">Adresse email du prospect.</param>
        /// <returns>Le prospect correspondant.</returns>
        public async Task<Prospect> RecupererProspectParEmail(string email)
        {
            return await prospectDAO.RecupererProspectParEmail(email);
        }

        /// <summary>
        /// Met à jour le statut d'un prospect.
        /// </summary>
        /// <param name="prospect">Prospect à mettre à jour</param>
        public async Task MettreAJourStatutProspect(Prospect prospect)
        {
            await prospectDAO.MettreAJourStatutProspect(prospect);
        }


        public async Task<Prospect> RecupererProspectParId(int id)
        {
            return await prospectDAO.RecupererProspectParId(id);
        }
    }
}
