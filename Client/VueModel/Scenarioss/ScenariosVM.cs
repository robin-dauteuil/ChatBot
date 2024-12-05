using Client.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Client.Reseau.DTO;
using Client.Reseau;
using Client.Model.Scenarioss;
using Client.VueModel.Prospectss;
using Client.VueModel.Conversationss;
using Client.Model.Prospectss;
using Client.Model.Campagness;

namespace Client.VueModel.Scenarioss
{
    /// <summary>
    /// VueModèle pour la gestion des scénarios, fournissant une interface entre le modèle et l'interface utilisateur.
    /// </summary>
    public class ScenariosVM : Notificateur
    {
        // DAO pour interagir avec la source de données des scénarios.
        private IScenarioDAO _scenarioDAO = new ScenarioDAO();

        // Modèle sous-jacent représentant les scénarios.
        private Scenarios _model;

        // Liste des scénarios sous forme de VueModèle.
        private List<ScenarioVM> _listeScenarios = new List<ScenarioVM>();

        /// <summary>
        /// Liste des scénarios exposée sous forme de VueModèle.
        /// </summary>
        public IEnumerable<ScenarioVM> listeScenarios
        {
            get
            {
                return _listeScenarios.OrderByDescending(s => s.DateModification);
            }
        }

        /// <summary>
        /// Constructeur avec un modèle de scénarios.
        /// </summary>
        /// <param name="model">Modèle de scénarios à associer.</param>
        public ScenariosVM(Scenarios model)
        {
            _model = model;
            _listeScenarios = new List<ScenarioVM>();
            _model.PropertyChanged += Model_PropertyChanged;
        }


        /// <summary>
        /// Constructeur par défaut, initialise un modèle vide.
        /// </summary>
        public ScenariosVM()
        {
   
            _model = new Scenarios();
            _scenarioDAO = new ScenarioDAO();
            _listeScenarios = new List<ScenarioVM>();
            _model.PropertyChanged += Model_PropertyChanged;
        }

        /// <summary>
        /// Gestionnaire pour propager les modifications du modèle sous-jacent vers le VueModèle.
        /// </summary>
        /// <param name="sender">Objet source.</param>
        /// <param name="e">Données de l'événement.</param>
        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_model.listeScenarios))
            {
                UpdateListeScenarios();
            }
        }

        /// <summary>
        /// Enregistre un scénario dans la source de données.
        /// </summary>
        /// <param name="scenarioVM"></param>
        /// <returns></returns>
        public async Task<ApiReponse> EnregistrerScenario(ScenarioVM scenarioVM)
        {
            ApiReponse apiReponse = await _scenarioDAO.EnregistrerScenario(scenarioVM.Model);
            await SetScenarios();
            return apiReponse;
        }

        /// <summary>
        /// Supprime un scénario de la source de données.
        /// </summary>
        /// <param name="scenarioVM"></param>
        /// <returns></returns>
        public async Task<ApiReponse> SupprimerScenario(ScenarioVM scenarioVM)
        {
            ApiReponse apiReponse = await _scenarioDAO.SupprimerScenario(scenarioVM.Id);
            await SetScenarios();
            return apiReponse;
        }

        /// <summary>
        /// Vérifie si un scénario est référencé dans Conversations
        /// </summary>
        /// <param name="idScenario"></param>
        /// <returns></returns>
        public async Task<ApiReponse> VerifierQuestionsScenario(int idScenario)
        {
            return await _scenarioDAO.VerifierQuestionsScenario(idScenario);
        }

        /// <summary>
        /// Met à jour la liste visuelle des prospects
        /// </summary>
        private void UpdateListeScenarios()
        {
            _listeScenarios.Clear();
            foreach (Scenario scenario in _model.listeScenarios)
            {
                _listeScenarios.Add(new ScenarioVM(scenario));
            }
            Notifier(nameof(listeScenarios));
        }

        /// <summary>
        /// Met à jour le modèle des scénarios en récupérant les données depuis le DAO.
        /// </summary>
        /// <returns>Tâche asynchrone pour la mise à jour des scénarios.</returns>
        public async Task SetScenarios()
        {
            _model.SetScenarios(await _scenarioDAO.RecupererTousScenarios());
        }

        /// <summary>
        /// Déclenche une campagne en utilisant un scénario et une liste de prospects.
        /// </summary>
        /// <param name="scenario">Scénario sélectionné pour la campagne.</param>
        /// <param name="prospectsVM">VueModèle des prospects pour récupérer les prospects sélectionnés.</param>
        /// <param name="nomCampagne">Nom de la campagne à créer.</param>
        public async Task<bool> DeclencherCampagne(ScenarioVM scenario, ProspectsVM prospectsVM, string nomCampagne)
        {
            // Récupérer les prospects sélectionnés depuis le VueModèle des prospects.
            List<ProspectVM> listeProspectVM = prospectsVM.ListeProspectsSelectionnes();
            List<Prospect> prospects = prospectsVM.ConvertirListeEnProspects(listeProspectVM);

            // Construire le DTO pour représenter les données de la campagne.
            CampagneDTO campagneDTO = new CampagneDTO
            {
                Scenario = scenario.Model,
                NomCampagne = nomCampagne,
                Prospects = prospects
            };

            // Déclencher la campagne via le DAO.
            bool result = await _scenarioDAO.DeclencherCampagne(campagneDTO);

            
            return result;
        }


        public async Task<List<ProspectVM>> VerifierConversationsEnCours(ProspectsVM prospectsVM)
        {
            ConversationsVM conversationsVM = new ConversationsVM();

            // Récupérer les prospects sélectionnés depuis le VueModèle des prospects.
            List<ProspectVM> listeProspectVM = prospectsVM.ListeProspectsSelectionnes();
            List<Prospect> prospects = prospectsVM.ConvertirListeEnProspects(listeProspectVM);

            List<Prospect> prospectsAvecConvEncours =  await conversationsVM.RecupererProspectsAvecConversationEnCours(prospects);


            List<ProspectVM> prospectVMConvEnCours = new List<ProspectVM>();
            foreach (Prospect prospect in prospectsAvecConvEncours)
            {
                ProspectVM prospectVM = new ProspectVM(prospect);
                prospectVMConvEnCours.Add(prospectVM);
            }

            return prospectVMConvEnCours;

        }
    }
}
