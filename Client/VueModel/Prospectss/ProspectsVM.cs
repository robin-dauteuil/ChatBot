using Client.Model.Conversationss;
using Client.Model.ImportFichier;
using Client.Model.Prospectss;
using Client.Model.Prospectss.FiltreProspect;
using Client.Reseau;
using Client.VueModel.Conversationss;
using System.ComponentModel;
using System.Text;

namespace Client.VueModel.Prospectss
{
    /// <summary>
    /// Vue-modèle de la page prospects
    /// </summary>
    public class ProspectsVM : Notificateur
    {

        private Prospects _model;

        private List<ProspectVM> _listeProspects;
        private List<ProspectVM> _listeProspectComplete;
        public List<ProspectVM> listProspectComplete
        {
            get => _listeProspectComplete;
        }


        private IProspectDAO _prospectDAO = new ProspectDAO();
        private IConversationDAO conversationDAO = new ConversationDAO();

        /// <summary>
        /// Obtient ou définit la liste des prospects.
        /// </summary>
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

        /// <summary>
        /// Crée une instance de la classe <see cref="ProspectsVM"/>.
        /// </summary>
        /// <param name="model">model Prospects</param>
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
            //listeProspects = _listeProspectComplete;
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
            ListTotal();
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


        /// <summary>
        /// Récupère les prospects avec une conversation en cours
        /// </summary>
        /// <param name="prospects">prospects </param>
        /// <returns>prospects avec une conversation en cours</returns>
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
        /// <returns>ApiReponse contenant le code et messaeg de reussite ou d'erreur</returns>
        public async Task<ApiReponse> ImporterCSV(List<ProspectVM> listeVm)
        {


            ApiReponse result = await _prospectDAO.ImporterProspects(ConvertirListeEnProspects(listeVm));

            await SetProspects();

            return result;
        }

        /// <summary>
        /// Construit un message d'erreur pour les prospects importés
        /// </summary>
        /// <param name="prospects">Liste des prospects à importer</param>
        /// <returns>message d'erreur</returns>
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

            if (troisSourcesOuPlus.Count > 0)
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
                    message.Append(Ressources.Strings.erreurNumTelExiste);
                    foreach (Prospect prospect in doublonsNumero)
                    {
                        message.Append(prospect.telephone + ", ");
                    }
                    message.Remove(message.Length - 2, 2);
                    message.Append(".\n \n " + Ressources.Strings.numTelPasRajoute + "\n \n \n");
                }
                if (troisSourcesOuPlus.Count > 0)
                {
                    message.Append(Ressources.Strings.prospect3sources);
                    foreach (Prospect prospect in troisSourcesOuPlus)
                    {
                        message.Append(prospect.telephone + ", ");
                    }
                    message.Remove(message.Length - 2, 2);
                    message.Append(".\n \n" + Ressources.Strings.prospectExistePasNouvelleSource + "\n \n \n");
                }
                message.Append(Ressources.Strings.confImportation);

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

        /// <summary>
        /// Ajoute un prospect à la base de données
        /// </summary>
        /// <param name="vueModel">Vm du prospect</param>
        /// <returns></returns>
        public async Task<ApiReponse> AjouterProspect(ProspectVM vueModel)
        {
            ApiReponse apiReponse = await _prospectDAO.AjouterProspect(vueModel.model);
            await SetProspects();
            return apiReponse;
        }


        /// <summary>
        /// Récupère la liste des sources de prospects
        /// </summary>
        /// <returns>Liste des sources</returns>
        public async Task<List<string>> RecupererToutesSources()
        {
            return await _prospectDAO.RecupererToutesSources();
        }


        /// <summary>
        /// Filtre les prospects en fonction des filtres passés en paramètre
        /// </summary>
        /// <param name="filtres">Filtre à utiliser</param>
        public async void FiltrerProspect(FiltresProspects filtres)
        {
            IFiltreurProspect filtreur = new FiltreurProspect();
            ListTotal();
            List<ProspectVM> listeFilter = await filtreur.Filtrer(_listeProspectComplete, filtres);
            List<Prospect> prospectsFiltres = listeFilter.Select(vm => vm.model).ToList();
            _model.SetProspects(prospectsFiltres);
        }

        /// <summary>
        /// Recherche un prospect dans la liste des prospects
        /// </summary>
        /// <param name="recherche">nom,prenom ou numero de telephone du prospect</param>
        /// <returns></returns>
        public async Task RechercherProspect(string recherche)
        {
            IFiltreurProspect filtreur = new FiltreurProspect();
            List<ProspectVM> listeFilter = await filtreur.Rechercher(_listeProspectComplete, recherche);
            List<Prospect> prospectsFiltres = listeFilter.Select(vm => vm.model).ToList();
            _model.SetProspects(prospectsFiltres);
        }

        /// <summary>
        /// Retourne la liste des prospects selectionnés
        /// </summary>
        /// <returns>liste ProspectVM</returns>
        public List<ProspectVM> ListeProspectsSelectionnes()
        {
            return _listeProspects.Where(p => p.EstSelectionne).ToList();
        }

        /// <summary>
        /// Ajoute un prospect à la liste noire
        /// </summary>
        /// <param name="prospectVM">prospect à ajouter à la liste noire</param>
        /// <returns></returns>
        public async Task<ApiReponse> AjouterListeNoireProspect(ProspectVM prospectVM)
        {
            ApiReponse apiReponse = await _prospectDAO.AjouterListeNoireProspect(prospectVM.model.idProspect);
            await SetProspects();
            return apiReponse;
        }

        /// <summary>
        /// Ajoute une source à un prospect
        /// </summary>
        /// <param name="vueModel">prospect à modifier</param>
        /// <returns></returns>
        public async Task AjouterSourceProspect(ProspectVM vueModel)
        {
            await _prospectDAO.AjouterSourceProspect(vueModel.model);
            await SetProspects();
        }

        /// <summary>
        /// Retire un prospect de la liste noire
        /// </summary>
        /// <param name="telephone">telephone du prospect à retirer de la liste noire</param>
        /// <returns></returns>
        public async Task<ApiReponse> RetirerListeNoireProspect(string telephone)
        {
            return await _prospectDAO.RetirerListeNoireProspect(telephone);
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

        /// <summary>
        /// Lit un fichier CSV et retourne une liste de ProspectVM
        /// </summary>
        /// <param name="chemin">emplacement du fichier</param>
        /// <param name="source">source de provenance</param>
        /// <returns></returns>
        public List<ProspectVM> LireFichierCSV(string chemin, string source)
        {
            IFichierImporteur importeurCSV = new FichierCSVImporteur();
            List<ProspectVM> listeVm = new List<ProspectVM>();
            listeVm = importeurCSV.ImporterFichier(chemin, source);


            return listeVm;

        }

        #endregion
    }
}
