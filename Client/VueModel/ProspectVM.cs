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


        // Propriétés mappées au modèle
        public int idProspect
        {
            get => _model.idProspect;
            set
            {
                if (_model.idProspect != value)
                {
                    _model.idProspect = value;
                    //Notifier(nameof(idProspect));
                }
            }
        }

        public string nom
        {
            get => _model.nom;
            set
            {
                if (_model.nom != value)
                {
                    _model.nom = value;
                    //Notifier(nameof(nom));
                }
            }
        }

        public string prenom
        {
            get => _model.prenom;
            set
            {
                if (_model.prenom != value)
                {
                    _model.prenom = value;
                    //Notifier(nameof(prenom));
                }
            }
        }

        public string telephone
        {
            get => _model.telephone;
            set
            {
                if (_model.telephone != value)
                {
                    _model.telephone = value;
                    //Notifier(nameof(telephone));
                }
            }
        }

        public DateTime dateImport
        {
            get => _model.dateImport;
            set
            {
                if (_model.dateImport != value)
                {
                    _model.dateImport = value;
                    //Notifier(nameof(dateImport));
                }
            }
        }

        public bool estBloque
        {
            get => _model.estBloque;
            set
            {
                if (_model.estBloque != value)
                {
                    _model.estBloque = value;
                    //Notifier(nameof(estBloque));
                }
            }
        }

        public Statut statut
        {
            get => _model.statut;
            set
            {
                if (_model.statut != value)
                {
                    _model.statut = value;
                    //Notifier(nameof(statut));
                }
            }
        }

        public List<string> sources
        {
            get => _model.sources;
            set
            {
                if (_model.sources != value)
                {
                    _model.sources = value;
                    
                }
            }
        }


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
