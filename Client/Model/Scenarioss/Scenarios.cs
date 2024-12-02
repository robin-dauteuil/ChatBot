using Client.VueModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    public class Scenarios : Notificateur
    {
        private List<Scenario> _listeScenarios = new List<Scenario>();

        public List<Scenario> listeScenarios { get => _listeScenarios; }

        public Scenarios()
        {
            _listeScenarios = new List<Scenario>();
        }

        public void AjouterScenario(Scenario scenario)
        {
            _listeScenarios.Add(scenario);
            Notifier(nameof(listeScenarios));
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
            Notifier(nameof(listeScenarios));
        }

    }
}
