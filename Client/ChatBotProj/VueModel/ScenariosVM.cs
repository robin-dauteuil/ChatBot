using Client.ChatBotProj.DTO;
using Client.ChatBotProj.Model;
using Client.ChatBotProj.Reseau;
using Client.Model;
using Client.VueModel;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.VueModel
{
    internal class ScenariosVM
    {
        
        private ScenarioDAO scenarioDAO = new ScenarioDAO();

        private Scenarios _model;

        private List<ScenarioVM> _listeScenarios = new List<ScenarioVM>();

                       

        public IEnumerable<ScenarioVM> listeScenarios
        {
            get
            {
                return _listeScenarios;
            }
        }

           
        public ScenariosVM(Scenarios model)
        {
            this._model = model;
            this._listeScenarios = new List<ScenarioVM>();
            this._model.PropertyChanged += Model_PropertyChanged;

        }
        public ScenariosVM()
        {
            this._model = new Scenarios();
            this._listeScenarios = new List<ScenarioVM>();
            this._model.PropertyChanged += Model_PropertyChanged;

        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "listeScenarios")
            {
                UpdateListeScenarios();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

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
            Notifier("listeScenarios");
        }

        /// <summary>
        /// Modifie la liste des Scenarios à l'aide du DAO
        /// </summary>
        /// <returns></returns>
        public async Task SetScenarios()
        {
            _model.SetScenarios(await scenarioDAO.RecupererTousScenarios());

        }


        public async void DeclencherCampagne(ScenarioVM scenario, ProspectsVM prospectsVM, string nomCampagne)
        {
            
            
            List<ProspectVM> listeProspectVM = prospectsVM.ListeProspectsSelectionnes();
            List<Prospect> prospects = prospectsVM.ConvertirListeEnProspects(listeProspectVM);

            // Construire le DTO de la campagne
            CampagneDTO campagneDTO = new CampagneDTO
            {
                Scenario= scenario.Model,
                NomCampagne = nomCampagne,
                Prospects = prospects
            };

            // Déclencher la campagne via le DAO
            bool result = await scenarioDAO.DeclencherCampagne(campagneDTO);

            
        }
    }
}
