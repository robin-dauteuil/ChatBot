using Client.Model.Conversationss;
using Client.Model.Prospectss;
using Client.Model.Prospectss.FiltreProspect;
using Client.Reseau;
using Client.VueModel.Conversationss;
using System.ComponentModel;
using System.Text;

namespace Client.VueModel.Prospectss
{
    public class ProspectsVM : Notificateur
    {

        private Prospects _model;

        private List<ProspectVM> _listeProspects;
        private List<ProspectVM> _listeProspectComplete;
        public List<ProspectVM> listProspectComplete
        {
            get => _listeProspectComplete;
        }

        //private List<ProspectVM> _prospectsSelectionnes;

        private IProspectDAO _prospectDAO = new ProspectDAO();
        private IConversationDAO conversationDAO = new ConversationDAO();

        public IEnumerable<ProspectVM> listeProspects
        {
            get
            {
                return _listeProspects;
            }
            set
            {
                _listeProspects = new List<ProspectVM>(value);
                Notifier(nameof(listeProspects));
            }
        }

        //public List<ProspectVM> ProspectsSelectionnes { get => _prospectsSelectionnes; set => _prospectsSelectionnes = value; }

        public ProspectsVM(Prospects model)
        {
            _model = model;
            _listeProspects = new List<ProspectVM>();
            _listeProspectComplete = new List<ProspectVM>();
            ListTotal();
            _model.PropertyChanged += Model_PropertyChanged;
        }

        private async void ListTotal()
        {
            var prospects = await _prospectDAO.RecupererTousProspects();
            if (prospects != null)
            {
                _listeProspectComplete = prospects.Select(p => new ProspectVM(p)).ToList();
            }
            listeProspects = _listeProspectComplete;
        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_model.listeProspects))
            {
                UpdateListeProspects();
            }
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
            Notifier(nameof(listeProspects));
        }

        /// <summary>
        /// Modifie un prospect existant en utilisant le DAO.
        /// </summary>
        /// <param name="prospectVM">Le ViewModel du prospect à modifier.</param>
        public async Task<ApiReponse> ModifierProspect(ProspectVM prospectVM)
        {
            ApiReponse res = await _prospectDAO.ModifierProspect(prospectVM.model);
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
            _listeProspectComplete = _model.listeProspects.Select(p => new ProspectVM(p)).ToList();
        }

        public async Task RecupererProspectsAvecConversationEnCours(List<Prospect> prospects)
        {
            _model.SetProspects(await conversationDAO.RecupererProspectsAvecConversationEnCours(prospects));

            listeProspects = new List<ProspectVM>();
            foreach (var prospect in _model.listeProspects)
            {
                _listeProspects.Add(new ProspectVM(prospect));
                
            }

        }


        /// <summary>
        /// Supprime un prospect à l'aide du DAO (Data Access Object).
        /// </summary>
        /// <param name="prospectVM">Le prospect à supprimer, représenté par une instance de <see cref="ProspectVM"/>.</param>
        /// <returns>Retourne un booléen indiquant si la suppression a réussi ou échoué.</returns>
        public async Task<bool> SupprimerProspect(ProspectVM prospectVM)
        {
            // Supprime le prospect du modèle de données à l'aide du DAO.
            bool res = await _prospectDAO.SupprimerProspect(prospectVM.model);

            // Met à jour la liste des prospects dans l'application après la suppression.
            await SetProspects();

            // Retourne le résultat de la suppression.
            return res;
        }

        /// <summary>
        /// Supprime une liste de prospects sélectionnés à l'aide du DAO (Data Access Object).
        /// </summary>
        /// <returns>Retourne un booléen indiquant si la suppression de la liste de prospects a réussi ou échoué.</returns>
        public async Task<bool> SupprimerListProspects()
        {
            // Récupère la liste des prospects sélectionnés.
            List<ProspectVM> listeVm = ListeProspectsSelectionnes();

            // Convertit les objets ProspectVM en objets Prospect et supprime-les en utilisant le DAO.
            bool res = await _prospectDAO.SupprimerListProspects(ConvertirListeEnProspects(listeVm));

            // Met à jour la liste des prospects dans l'application après la suppression.
            await SetProspects();


            return res;
        }

        /// <summary>
        /// Importe un fichier CSV contenant des prospects et ajoute les prospects dans la base de données.
        /// </summary>
        /// <param name="chemin">Le chemin du fichier CSV à importer.</param>
        /// <param name="source">La source d'importation pour ces prospects</param>
        /// <returns>Retourne un booléen indiquant si l'importation a réussi ou échoué.</returns>
        public async Task<ApiReponse> ImporterCSV(List<ProspectVM> listeVm)
        {

            /*
            IFichierImporteur importeurCSV = new FichierCSVImporteur();

            // Importe les données du fichier CSV en une liste de ProspectVM.
            List<ProspectVM> listeVm = new List<ProspectVM>();
            listeVm = importeurCSV.ImporterFichier(chemin, source);

            // Utilise le DAO pour importer la liste des prospects dans la base de données.
            bool result = await _prospectDAO.ImporterProspects(ConvertirListeEnProspects(listeVm));

            // Met à jour la liste des prospects dans l'application après l'importation.
            await SetProspects();

            
            return result;*/

            ApiReponse result = await _prospectDAO.ImporterProspects(ConvertirListeEnProspects(listeVm));

            await SetProspects();

            return result;
        }

        public async Task<StringBuilder> ProspectInfoImporter(List<Prospect> prospects)
        {
            // Initialiser les listes comme vides
            var doublonsNumero = new List<Prospect>();
            var troisSourcesOuPlus = new List<Prospect>();

            //On récupère tous les prospects ayant le même numéro de téléphone que ceux importés (donc qui existent déjà dans la base de données)
            doublonsNumero = _model.listeProspects.Where(p => prospects.Any(prospect => prospect.telephone == p.telephone)).ToList();

            //On récupère tous les prospect ayant déjà 3 sources ou plus quand bien même le maximum est 3
            troisSourcesOuPlus = _model.listeProspects.Where(p => p.sources.Count >= 3).ToList();

            StringBuilder message = new StringBuilder();

            if(troisSourcesOuPlus.Count > 0)
            {
                foreach (Prospect prospect in troisSourcesOuPlus)
                {
                    doublonsNumero.Remove(prospect);
                }
            }

            if (doublonsNumero.Count > 0 || troisSourcesOuPlus.Count > 0)
            {

                if (doublonsNumero.Count > 0)
                {
                    message.Append("Les numéros de téléphone suivants existent déjà dans la base de données : ");
                    foreach (Prospect prospect in doublonsNumero)
                    {
                        message.Append(prospect.telephone + ", ");
                    }
                    message.Remove(message.Length - 2, 2);
                    message.Append(".\n \n Ils ne seront donc pas rajouté et la source leur sera rajouté. \n \n \n");
                }
                if (troisSourcesOuPlus.Count > 0)
                {
                    message.Append("Les prospects suivants ont déjà 3 sources : ");
                    foreach (Prospect prospect in troisSourcesOuPlus)
                    {
                        message.Append(prospect.telephone + ", ");
                    }
                    message.Remove(message.Length - 2, 2);
                    message.Append(".\n \nCes prospects existent déjà et la nouvelle source ne leur sera donc pas rajouté. \n \n \n");
                }
                message.Append("Voulez-vous continuer l'importation ?");

            }
            return message;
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
            List<ProspectVM> listeFilter = await filtreur.Filtrer(_listeProspectComplete, filtres);
            List<Prospect> prospectsFiltres = listeFilter.Select(vm => vm.model).ToList();
            _model.SetProspects(prospectsFiltres);
        }


        public async Task RechercherProspect(string recherche)
        {
            IFiltreurProspect filtreur = new FiltreurProspect();
            List<ProspectVM> listeFilter = await filtreur.Rechercher(_listeProspectComplete, recherche);
            List<Prospect> prospectsFiltres = listeFilter.Select(vm => vm.model).ToList();
            _model.SetProspects(prospectsFiltres);
        }

        public List<ProspectVM> ListeProspectsSelectionnes()
        {
            return _listeProspects.Where(p => p.EstSelectionne).ToList();
        }

        public async Task<ApiReponse> AjouterListeNoireProspect(ProspectVM prospectVM)
        {
            ApiReponse apiReponse = await _prospectDAO.AjouterListeNoireProspect(prospectVM.model.idProspect);
            await SetProspects();
            return apiReponse;
        }


        public async Task AjouterSourceProspect(ProspectVM vueModel)
        {
            await _prospectDAO.AjouterSourceProspect(vueModel.model);
            await SetProspects();
        }

        public async Task ChargerConversationsPourTousProspects()
        {
            foreach (var prospectVM in listeProspects)
            {
                // Récupérer la conversation pour le prospect donné
                var conversation = await conversationDAO.RecupererConversationProspectEnCours(prospectVM.model.idProspect);
            }

            // Notifie que la liste a changé
            Notifier(nameof(listeProspects));
        }
        #endregion
    }
}
