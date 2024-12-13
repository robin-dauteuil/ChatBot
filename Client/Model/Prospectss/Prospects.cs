using Client.VueModel;
using System.ComponentModel;


namespace Client.Model.Prospectss
{
    /// <summary>
    /// Représente une collection de prospects, offrant des fonctionnalités pour gérer et notifier les changements de la liste.
    /// </summary>
    public class Prospects : Notificateur
    {
        private List<Prospect> _listeProspects = new List<Prospect>();


        /// <summary>
        /// Obtient la liste des prospects.
        /// </summary>
        public List<Prospect> listeProspects
        { 
            get{return new List<Prospect> (_listeProspects); } 
        }


        /// <summary>
        /// initialise une nouvelle instance de la classe <see cref="Prospects"/>, initailise la liste des prospects.
        /// </summary>
        public Prospects()
        {
            _listeProspects = new List<Prospect>();
        }


        /// <summary>
        /// Ajoute un prospect à la liste et déclenche une notification de changement.
        /// </summary>
        /// <param name="prospect">Le prospect à ajouter.</param>
        public void AjouterProspect(Prospect prospect)
        {
            _listeProspects.Add(prospect);
            Notifier(nameof(listeProspects));
        }

        /// <summary>
        /// Change la liste des utilisateurs
        /// </summary>
        /// <param name="list">Nouvelle liste des utilisateurs</param>
        public void SetProspects(IEnumerable<Prospect> list)
        {
            _listeProspects.Clear();
            if(list == null)
            {
                _listeProspects = new List<Prospect>();
            }
            else
            {
                foreach (Prospect prospect in list)
                {
                    _listeProspects.Add(prospect);
                }
            }
            
            Notifier(nameof(listeProspects));
        }




    }
}
