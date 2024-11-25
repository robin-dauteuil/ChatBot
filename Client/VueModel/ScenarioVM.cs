using Client.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.VueModel
{
    /*
    public class ScenarioVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Scenario model;

        public int Id
        {
            get { return model.id; }
            set { model.id = value; }
        }

        public Scenario Model { get { return model; } }

        public string Nom
        {
            get { return model.nom; }
            set { model.nom = value; }
        }

        public List<Question> Questions
        {
            get { return model.questions; }
        }

        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != null) Notifier(e.PropertyName);
        }

    }*/
}
