using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.Model
{
    internal class Scenarios : INotifyPropertyChanged
    {
        private List<Scenario> _listeScenarios = new List<Scenario>();

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<Scenario> listeScenarios { get => _listeScenarios; }

        public Scenarios()
        {
            _listeScenarios = new List<Scenario>();
        }

        public void AjouterProspect(Scenario scenario)
        {
            _listeScenarios.Add(scenario);
            Notifier("listeScenarios");
        }


        protected void Notifier(string nom)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nom));
        }


        /// <summary>
        /// Change la liste des utilisateurs
        /// </summary>
        /// <param name="list">Nouvelle liste des utilisateurs</param>
        public void SetScenarios(IEnumerable<Scenario> list)
        {
            _listeScenarios.Clear();
            foreach (Scenario scenario in list)
            {
                _listeScenarios.Add(scenario);
            }
            Notifier("listeScenarios");
        }

    }
}
