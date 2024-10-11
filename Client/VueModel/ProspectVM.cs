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


        // Propriétés reliées directement au modèle `Prospect`
        public int idProspect
        {
            get => _model.idProspect;
            set
            {
                _model.idProspect = value;
                
            }
        }

        public string nom
        {
            get => _model.nom;
            set
            {
                _model.nom = value;
                
            }
        }

        public string prenom
        {
            get => _model.prenom;
            set
            {
                _model.prenom = value;
                
            }
        }

        public string telephone
        {
            get => _model.telephone;
            set
            {
                _model.telephone = value;
                
            }
        }

        public DateTime dateImport
        {
            get => _model.dateImport;
            set
            {
                _model.dateImport = value;
                
            }
        }

        public bool estBloque
        {
            get => _model.estBloque;
            set
            {
                _model.estBloque = value;
                
            }
        }

        public Statut statut
        {
            get => _model.statut;
            set
            {
                _model.statut = value;
                
            }
        }

        public List<string> sources
        {
            get => _model.sources;
            set
            {
                _model.sources = value;
                
            }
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
