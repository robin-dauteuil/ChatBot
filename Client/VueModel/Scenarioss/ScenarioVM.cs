using Client.Model.Scenarioss;
using System.ComponentModel;

namespace Client.VueModel.Scenarioss
{
    public class ScenarioVM : Notificateur
    {
        private Scenario _model;

        public Scenario model { get { return _model; } }

        public int id
        {
            get { return _model.id; }
            set { _model.id = value; }
        }

        public string nom
        {
            get { return _model.nom; }
            set { _model.nom = value; }
        }

        public Question questionInitiale
        {
            get { return _model.questionInitiale; }
        }

        public ScenarioVM(Scenario model)
        {
            this._model = model;
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != null) Notifier(e.PropertyName);
        }

    }
}
