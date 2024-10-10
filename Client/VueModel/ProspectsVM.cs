using Client.Model;
using Client.Reseau;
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
        /// Met à jour la liste visuelle des utilisateurs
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
        /// Modifie un prospect existant en utilisant le DAO.
        /// </summary>
        /// <param name="prospectVM">Le ViewModel du prospect à modifier.</param>
        public async Task<bool> ModifierProspect(ProspectVM prospectVM)
        {
            return await _prospectDAO.ModifierProspect(prospectVM.model);
        }

        /// <summary>
        /// Récupère la liste des sources associées à un prospect en utilisant le DAO.
        /// </summary>
        /// <param name="id">L'ID du prospect.</param>
        /// <returns>Une liste de chaînes de caractères représentant les sources du prospect.</returns>
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            return await _prospectDAO.RecupererSourcesDeProspect(id);
        }


        /// <summary>
        /// Supprime un invité à l'aide du DAO
        /// </summary>
        /// <param name="inviteVM">invité à supprimer</param>
        public async void SupprimerProspect(ProspectVM prospectVM)
        {
            await _prospectDAO.SupprimerProspect(prospectVM.model);
            //model.SetInvites(await new ProspectDAO().GetAllInvites());
        }

        #endregion
    }
}
