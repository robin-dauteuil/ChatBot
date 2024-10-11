using Client.Model;
using Client.Reseau;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.VueModel
{
    public class ProspectsVM : INotifyPropertyChanged
    {

        private Prospects _model;

        private List<ProspectVM> _listeProspects;

        private IProspectDAO _prospectDAO = new ProspectDAO();

        public IEnumerable<ProspectVM> listeProspects
        {
            get
            {
                return _listeProspects;
            }
        }


        public ProspectsVM(Prospects model) 
        {
            this._model = model;
            this._listeProspects = new List<ProspectVM>();
            this._model.PropertyChanged += Model_PropertyChanged;

        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "listeProspects")
            {
                UpdateListeProspects();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        #region --------------- Methodes ---------------
        /// <summary>
        /// Met à jour la liste visuelle des prospects
        /// </summary>
        private void UpdateListeProspects()
        {
            _listeProspects.Clear();
            foreach (Prospect prospect in _model.listeProspects)
            {
                _listeProspects.Add(new ProspectVM(prospect));
            }
            Notifier("listeProspects");
        }

        /// <summary>
        /// Modifie la liste des prospects à l'aide du DAO
        /// </summary>
        /// <returns></returns>
        public async Task SetProspects()
        {
            _model.SetProspects(await _prospectDAO.RecupererTousProspects());
        }


        /// <summary>
        /// Supprime un prospect à l'aide du DAO
        /// </summary>
        /// <param name="prospectVM">prospect à supprimer</param>
        public async void SupprimerProspect(ProspectVM prospectVM)
        {
            await _prospectDAO.SupprimerProspect(prospectVM.model);
            //model.SetInvites(await new ProspectDAO().GetAllInvites());
        }

        #endregion
    }
}
