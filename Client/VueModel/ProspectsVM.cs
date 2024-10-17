using Client.Donnees;
using Client.Model;
using Client.Model.FiltreProspect;
using Client.Reseau;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using Xceed.Wpf.AvalonDock.Properties;

namespace Client.VueModel
{
    public class ProspectsVM : INotifyPropertyChanged
    {

        private Prospects _model;

        private List<ProspectVM> _listeProspects = new List<ProspectVM>();

        //private List<ProspectVM> _prospectsSelectionnes;

        private IProspectDAO _prospectDAO = new ProspectDAO();

        public IEnumerable<ProspectVM> listeProspects
        {
            get
            {
                return _listeProspects;
            }
        }

        //public List<ProspectVM> ProspectsSelectionnes { get => _prospectsSelectionnes; set => _prospectsSelectionnes = value; }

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
        /// Modifie un prospect existant en utilisant le DAO.
        /// </summary>
        /// <param name="prospectVM">Le ViewModel du prospect à modifier.</param>
        public async Task<bool> ModifierProspect(ProspectVM prospectVM)
        {
            bool res = await _prospectDAO.ModifierProspect(prospectVM.model);
            await SetProspects();
            return res;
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
        public async Task<bool> SupprimerProspect(ProspectVM prospectVM)
        {
            bool res = await _prospectDAO.SupprimerProspect(prospectVM.model);
            await SetProspects();
            return res;
        }
        /// <summary>
        /// Supprime une liste de  prospects à l'aide du DAO
        /// </summary>
        public async Task<bool> SupprimerListProspects()
        {
            List<ProspectVM> listeVm = ListeProspectsSelectionnes();
            bool res = await _prospectDAO.SupprimerListProspects(ConvertirListeEnProspects(listeVm));
            await SetProspects();
            return res;
        }

        public async Task<bool> ImporterCSV(string chemin, string source)
        {
            IFichierImporteur importeurCSV = new FichierCSVImporteur();
            List<ProspectVM> listeVm = new List<ProspectVM>();
            listeVm =  importeurCSV.ImporterFichier(chemin,source);

            bool result = await _prospectDAO.ImporterProspects(ConvertirListeEnProspects(listeVm));

            await SetProspects();

            return result;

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
        public async Task AjouterProspect(ProspectVM vueModel)
        {
            await _prospectDAO.AjouterProspect(vueModel.model);
            await SetProspects();
        }

        public async Task<List<string>> RecupererToutesSources()
        {
            return await _prospectDAO.RecupererToutesSources();
        }

        public async void FiltrerProspect(FiltresProspects filtres) 
        {
            IFiltreurProspect filtreur = new FiltreurProspect();           
            List<ProspectVM> listeFilter = await filtreur.Filtrer(this._listeProspects, filtres);
            List<Prospect> prospectsFiltres = listeFilter.Select(vm => vm.model).ToList();
            _model.SetProspects(prospectsFiltres);
        }


        public async Task RechercherProspect(string recherche)
        {
            IFiltreurProspect filtreur = new FiltreurProspect();
            List<ProspectVM> listeFilter = await filtreur.Rechercher(this._listeProspects, recherche);
            List<Prospect> prospectsFiltres = listeFilter.Select(vm => vm.model).ToList();
            _model.SetProspects(prospectsFiltres);
        }

        public List<ProspectVM> ListeProspectsSelectionnes()
        {
            return _listeProspects.Where(p => p.EstSelectionne).ToList();
        }

        public async Task<bool> AjouterListeNoireProspect(ProspectVM prospectVM)
        {
            bool res = await _prospectDAO.AjouterListeNoireProspect(prospectVM.model.idProspect);
            await SetProspects();
            return res;
        }

        public async Task<bool> RetirerListeNoireProspect(int id)
        {
            bool res = await _prospectDAO.RetirerListeNoireProspect(id);
            await SetProspects();
            return res;
        }

        public async Task AjouterSourceProspect(ProspectVM vueModel)
        {
            await _prospectDAO.AjouterSourceProspect(vueModel.model);
            await SetProspects();
        }
        #endregion
    }
}
