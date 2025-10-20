using Client.Model.Prospectss;
using Serveur.Data;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    internal class ChatBotManager
    {
        private ScenarioDAOChatbot scenarioDAO = new ScenarioDAOChatbot();
        private CampagneDAO campagneDAO = new CampagneDAO();    

        private static ScenarioChatbot scenario;

        public static ScenarioChatbot Scenario
        {
            get { return scenario; }
            set { scenario = value; }
        }

        public ChatBotManager()
        {
            this.InitScenario();
        }

        private static ChatBotManager instance;

        public static ChatBotManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ChatBotManager();
                }
                return instance;
            }
        }

        private IParser parser = new Parser();

        private ChatBot chatBot = new ChatBot();
        private IMessageAdapteur messageAdapteur = new MessageConsoleAdapteur();

        public async void DeclencherCampagne(ScenarioChatbot scenario, List<Prospect> prospects, string nomCampagne)
        {

            string question = scenario.questionInitiale.message;
            foreach (Prospect prospect in prospects)
            {
               // await this.campagneDAO.CreerCampagneAvecConversations(scenario, prospect, nomCampagne);
                //this.messageAdapteur.EnvoyerMessage(question, prospect);
            }
            
        }



        public void RecevoirReponse(Prospect prospect, string message)
        {

            ENUM_REPONSES response = parser.ConvertMessageToResponse(message);

            string questionSuivante;
            try
            {
                 questionSuivante = chatBot.RecupererQuestionSuivante(ChatBotManager.Scenario, response);
            }
            catch(ExceptionFinScenario)
            {
                questionSuivante = "Merci pour votre participation. A bientôt !";
            }


            messageAdapteur.EnvoyerMessage(questionSuivante, prospect);

        }


        public async Task<ScenarioChatbot> RecupererScenario(int idScenario)
        {
            ScenarioChatbot scenario = await scenarioDAO.LoadScenarioAsync(idScenario);

            return scenario;
        }



        public async Task<List<ScenarioChatbot>> RecupererTousScenarios()
        {
            List<ScenarioChatbot> scenarios = await scenarioDAO.RecupererTousScenarios();

            return scenarios;
        }



        private void InitScenario()
        {
            ChatBotManager.scenario = new ScenarioChatbot();

            Prospect prospect1 = new Prospect { prenom = "Jean" };

            List<Prospect> prospects = new List<Prospect> { prospect1 };

            scenario = new ScenarioChatbot();

            // Création des questions
            QuestionChatbot question1 = new QuestionChatbot { message = "Bonjour ! Quel est votre prénom ?" };
            QuestionChatbot question2 = new QuestionChatbot { message = "{Prénom}, êtes-vous prêt(e) à commencer l'estimation de votre bien ? (répondez par \"OUI\" ou \"NON\")" };
            QuestionChatbot questionService = new QuestionChatbot { message = "Souhaitez-vous en savoir plus sur nos services ? (répondez par \"OUI\" ou \"NON\")" };
            QuestionChatbot question3 = new QuestionChatbot { message = "Parfait, quelle est l'adresse de votre bien ?" };
            QuestionChatbot question4 = new QuestionChatbot { message = "Quelle est la superficie de votre bien en m2 ? (approximatif)" };
            QuestionChatbot question5 = new QuestionChatbot { message = "Envisagez-vous de vendre votre bien dans les prochains mois ? (\"OUI\" ou \"NON\")" };
            QuestionChatbot questionDateVente = new QuestionChatbot { message = "Avez-vous une date en tête pour la mise en vente ?" };
            QuestionChatbot question6 = new QuestionChatbot { message = "Souhaitez-vous être recontacté pour finaliser votre estimation ? (\"OUI\" ou \"NON\")" };
            QuestionChatbot questionFinaleOui = new QuestionChatbot { message = "Merci pour toutes ces informations ! Nous vous contacterons bientôt pour finaliser votre estimation." };
            QuestionChatbot questionFinaleNon = new QuestionChatbot { message = "Merci ! N'hésitez pas à revenir vers nous si vous souhaitez des informations complémentaires." };
            QuestionChatbot questionFinEstimation = new QuestionChatbot { message = "Merci pour votre temps ! Bonne journée." };
            QuestionChatbot questionFinService = new QuestionChatbot { message = "Merci d'avoir appris plus sur nos services ! Bonne journée." };

            // Ajouter les transitions pour chaque question
            question1.AjouterTransition(ENUM_REPONSES.TOUTES, question2); // Passe à la confirmation après le prénom

            // Confirmation de début d'estimation
            question2.AjouterTransition(ENUM_REPONSES.OUI, question3);    // Si "OUI", passe à la question sur l'adresse
            question2.AjouterTransition(ENUM_REPONSES.NON, questionService); // Si "NON", demande si l'utilisateur souhaite en savoir plus sur les services

            // Information sur les services
            questionService.AjouterTransition(ENUM_REPONSES.OUI, questionFinService); // Si "OUI", fin d'estimation avec informations sur les services
            questionService.AjouterTransition(ENUM_REPONSES.NON, questionFinEstimation); // Si "NON", termine l'estimation

            // Demande de l'adresse
            question3.AjouterTransition(ENUM_REPONSES.TOUTES, question4); // Passe à la question sur la superficie après l'adresse

            // Demande de la superficie
            question4.AjouterTransition(ENUM_REPONSES.TOUTES, question5); // Si réponse textuelle, passe à l'intention de vente

            // Questions sur la vente dans les prochains mois
            question5.AjouterTransition(ENUM_REPONSES.OUI, questionDateVente);    // Si "OUI", demande une date de mise en vente
            question5.AjouterTransition(ENUM_REPONSES.NON, questionFinaleNon); // Si "NON", termine sans contact

            // Demande de date de vente, puis contact final
            questionDateVente.AjouterTransition(ENUM_REPONSES.TOUTES, question6); // Passe à la demande de contact après la date

            // Question de contact pour finalisation
            question6.AjouterTransition(ENUM_REPONSES.OUI, questionFinaleOui); // Si "OUI", message final avec contact
            question6.AjouterTransition(ENUM_REPONSES.NON, questionFinaleNon); // Si "NON", message final sans contact

            // Initialiser le scénario avec la première question
            scenario.questionInitiale = question1;
            
        }
    }
}
