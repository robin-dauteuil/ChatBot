using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.VueModel.Scenarioss
{
    /// <summary>
    /// VueModèle (ViewModel) pour représenter un scénario dans l'interface utilisateur.
    /// </summary>
    public class ScenarioVM : INotifyPropertyChanged
    {
        /// <summary>
        /// Événement déclenché lorsqu'une propriété de l'objet est modifiée.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        // Modèle de données sous-jacent représentant le scénario.
        private Scenario model;

        /// <summary>
        /// Accès au modèle sous-jacent.
        /// </summary>
        public Scenario Model { get { return model; } }

        /// <summary>
        /// Identifiant unique du scénario.
        /// </summary>
        public int Id
        {
            get { return model.id; }
            set
            {
                model.id = value;
                Notifier(nameof(Id));
            }
        }

        /// <summary>
        /// Nom du scénario.
        /// </summary>
        public string Nom
        {
            get { return model.nom; }
            set
            {
                model.nom = value;
                Notifier(nameof(Nom));
            }
        }

        /// <summary>
        /// Question initiale associée au scénario.
        /// </summary>
        public Question QuestionInitiale
        {
            get { return model.questionInitiale; }
        }

        /// <summary>
        /// Constructeur de la classe ScenarioVM.
        /// </summary>
        /// <param name="model">Le modèle de scénario à encapsuler dans ce VueModèle.</param>
        public ScenarioVM(Scenario model)
        {
            this.model = model;
        }

        /// <summary>
        /// Notifie l'interface utilisateur qu'une propriété a été modifiée.
        /// </summary>
        /// <param name="name">Nom de la propriété modifiée.</param>
        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        /// <summary>
        /// Gestionnaire d'événements pour notifier les modifications de propriétés dans le modèle sous-jacent.
        /// </summary>
        /// <param name="sender">L'objet source de l'événement.</param>
        /// <param name="e">Données associées à l'événement.</param>
        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != null) Notifier(e.PropertyName);
        }
    }
}
