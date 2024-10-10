using Model;
using Serveur.Data;

namespace Serveur.Model
{
    public class ProspectManager
    {

        /// <summary>
        /// Design pattern du Singleton
        /// </summary>
        private static ProspectManager instance;

        private IProspectDAOServeur prospectDAO = new ProspectDAO();

        public static ProspectManager Instance
        {
            get
            {
                if (instance == null) instance = new ProspectManager();
                return instance;
            }
        }


        public IEnumerable<Prospect> RecupererTousProspects()
        {
            return prospectDAO.RécupererTousProspects();
        }


        /// <summary>
        /// Retourne un booléen traduisant le succès ou l'échec de la suppression d'un invité
        /// </summary>
        /// <param name="id">id de l'invité à supprimer</param>
        /// <returns></returns>
        public bool SupprimerProspect(int id)
        {
            return prospectDAO.SupprimerProspect(id);
        }


        public bool ImporterProspects(List<Prospect> prospects) 
        {
            return prospectDAO.ImporterProspects(prospects);
        }

        public bool AjouterProspect(Prospect? prospect)
        {
            return prospectDAO.AjouterProspect(prospect);
        }
    }
}
