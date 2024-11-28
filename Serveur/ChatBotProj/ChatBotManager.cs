using Serveur.ChatBotProj;
using Serveur.ChatBotProj.Data;
using Serveur.Data;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ChatBotProj
{
    internal class ChatBotManager
    {
        private ScenarioDAOChatbot scenarioDAO = new ScenarioDAOChatbot();

        private CampagneDAO campagneDAO = new CampagneDAO();  
        
        private IConversationDAO conversationDAO = new ConversationDAO();


        public ChatBotManager()
        {
           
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

        public async void DeclencherCampagne(Scenario scenario, List<Prospect> prospects, string nomCampagne)
        {
            string question = scenario.questionInitiale.message;
            foreach (Prospect prospect in prospects)
            {
                await this.campagneDAO.CreerCampagneAvecConversations(scenario, prospect, nomCampagne);
                Conversation? conversation = await conversationDAO.RecupererConversationProspect(prospect.idProspect);
                await conversationDAO.InsererMessageChatBot(question, conversation);  
                this.messageAdapteur.EnvoyerMessage(question, prospect);
            }
        }



        public async void RecevoirReponse(Prospect prospect, string message)
        {

            Conversation conversationEncours = await RecupererConversation(prospect.idProspect);

            string reponse = parser.ParseReponse(message);
            //ENUM_REPONSES response = parser.ConvertMessageToResponse(message);
            Question actuelle = conversationEncours.questionActuelle;
            await conversationDAO.InsererMessageProspect(reponse, conversationEncours);

            Question questionSuivante = new Question();
            string questionSuivanteMessage;
            try
            {
               questionSuivante = chatBot.RecupererQuestionSuivante(actuelle, reponse);
               questionSuivanteMessage = questionSuivante.message; 
               await conversationDAO.MettreAJourQuestionActuelle(conversationEncours, questionSuivante);
            }
            catch(ExceptionFinScenario)
            {
                questionSuivanteMessage = "Merci pour votre participation. A bientôt !";
            }
             
            
            await conversationDAO.InsererMessageChatBot(questionSuivanteMessage, conversationEncours);
            messageAdapteur.EnvoyerMessage(questionSuivanteMessage, prospect);
            



        }


        private async Task<Conversation> RecupererConversation(int idProspect)
        {
            Conversation conversation = await conversationDAO.RecupererConversationProspect(idProspect);
            return conversation;
        }


        public async Task<Scenario> RecupererScenario(int idScenario)
        {
            Scenario scenario = await scenarioDAO.LoadScenarioAsync(idScenario);

            return scenario;
        }



        public async Task<List<Scenario>> RecupererTousScenarios()
        {
            List<Scenario> scenarios = await scenarioDAO.RecupererTousScenarios();

            return scenarios;
        }


    }
}
