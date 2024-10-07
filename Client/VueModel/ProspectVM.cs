using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Client.VueModel
{
    public class ProspectVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Prospect _model;


        public Prospect model { get { return _model; } }
        public ProspectVM(Prospect model)
        {
            this._model = model;
            this._model.PropertyChanged += Model_PropertyChanged;
        }

        public void copy(ProspectVM copy) { }

        /*
        public object Clone()
        {
            return new ProspectVM((Prospect)_model.Clone());
        }*/

        

        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != null) Notifier(e.PropertyName);
        }
    }
}
