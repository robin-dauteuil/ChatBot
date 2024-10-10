using Client.Donnees;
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
        private Prospects prospects;

        public IEnumerable<ProspectVM> listeProspects
        {
            get
            {
                return _listeProspects;
            }
        }


        public ProspectsVM(ProspectsVM model) 
        {
            this._model.PropertyChanged += Model_PropertyChanged;

        }

        public ProspectsVM(Prospects prospects)
        {
            this.prospects = prospects;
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
        /// Supprime un invité à l'aide du DAO
        /// </summary>
        /// <param name="inviteVM">invité à supprimer</param>
        public async void SupprimerProspect(ProspectVM prospectVM)
        {
            await _prospectDAO.SupprimerProspect(prospectVM.model);
            //model.SetInvites(await new ProspectDAO().GetAllInvites());
        }



        public async Task<bool> ImporterCSV(string chemin, string source)
        {
            IFichierImporteur importeurCSV = new FichierCSVImporteur();
            List<ProspectVM> l = new List<ProspectVM>();
            l =  importeurCSV.ImporterFichier(chemin,source);

            bool taskResult = await _prospectDAO.ImporterProspects(ConvertirListeEnProspects(l));

            return taskResult;

        }

        // <summary>
        /// Méthode statique pour convertir une liste de ProspectVM en liste de Prospect.
        /// </summary>
        public List<Prospect> ConvertirListeEnProspects(List<ProspectVM> prospectVMs)
        {
            List<Prospect> prospects = new List<Prospect>();
            foreach (var prospectVM in prospectVMs)
            {
                prospects.Add(prospectVM.model);
            }
            return prospects;
        }
        public async void AjouterProspect(ProspectVM vueModel)
        {
            await _prospectDAO.AjouterProspect(vueModel.model);
        }

        #endregion
    }
}
