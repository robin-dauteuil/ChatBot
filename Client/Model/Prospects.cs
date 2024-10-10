using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using Model;


namespace Client.Model
{
    public class Prospects : INotifyPropertyChanged
    {
        private List<Prospect> _listeProspects;

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<Prospect> listeProspects { get => _listeProspects; set => _listeProspects = value; }

        public Prospects()
        {
            _listeProspects = new List<Prospect>();
        }

        public void AjouterProspect(Prospect prospect)
        {
            _listeProspects.Add(prospect);
            Notifier("listeProspects");
        }
        public void ModifierProspect(Prospect prospect)
        {

        }
        public void SupprimerProspect(Prospect prospect)
        {
            
        }
        public void RecupererProspectParId(int idProspect)
        {

        }
        public void RecupererTousProspects()
        {

        }
        protected void Notifier(string nom)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nom));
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
            Notifier("listeProspects");
        }


        

    }
}
