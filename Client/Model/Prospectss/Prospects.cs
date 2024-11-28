using Client.VueModel;
using System.ComponentModel;


namespace Client.Model.Prospectss
{
    public class Prospects : Notificateur
    {
        private List<Prospect> _listeProspects = new List<Prospect>();

        public List<Prospect> listeProspects { get => _listeProspects; }

        public Prospects()
        {
            _listeProspects = new List<Prospect>();
        }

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
            foreach (Prospect prospect in list)
            {
                _listeProspects.Add(prospect);
            }
            Notifier(nameof(listeProspects));
        }




    }
}
