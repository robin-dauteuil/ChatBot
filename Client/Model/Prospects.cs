using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;


namespace Client.Model
{
    public class Prospects : INotifyPropertyChanged
    {
        private List<Prospect> _prospects;

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<Prospect> prospects { get => _prospects; set => _prospects = value; }


        public void AjouterProspect(Prospect prospect)
        {
            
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
    }
}
