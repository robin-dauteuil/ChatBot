using Client.VueModel;
using System.Collections.Generic;

namespace Client.Model.Scenarioss
{
    /// <summary>
    /// Gère une collection de scénarios et fournit des notifications en cas de modification de la liste.
    /// </summary>
    public class Scenarios : Notificateur
    {
        private List<Scenario> _listeScenarios;

        /// <summary>
        /// Obtient la liste des scénarios.
        /// </summary>
        public List<Scenario> listeScenarios
        {
            get { return new List<Scenario>(_listeScenarios); }
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Scenarios"/>.
        /// </summary>
        public Scenarios()
        {
            _listeScenarios = new List<Scenario>();
        }

        /// <summary>
        /// Ajoute un nouveau scénario à la liste.
        /// </summary>
        /// <param name="scenario">Le scénario à ajouter.</param>
        public void AjouterScenario(Scenario scenario)
        {
            _listeScenarios.Add(scenario);
            Notifier(nameof(listeScenarios));
        }

        /// <summary>
        /// Remplace la liste actuelle de scénarios par une nouvelle liste.
        /// </summary>
        /// <param name="list">La nouvelle liste de scénarios.</param>
        public void SetScenarios(IEnumerable<Scenario> list)
        {
            _listeScenarios.Clear();
            _listeScenarios.AddRange(list);
            Notifier(nameof(listeScenarios));
        }
    }
}
