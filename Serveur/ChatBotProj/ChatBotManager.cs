using Serveur.ChatBotProj;
using Serveur.ChatBotProj.Data;
using Serveur.ChatBotProj.ExceptionChatBot;
using Serveur.Data;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Classe principale de gestion du chatbot.
    /// Responsable de la coordination entre les scénarios, les campagnes, les conversations, et le chatbot.
    /// </summary>
    internal class ChatBotManager
    {
        
        private IScenarioDAO scenarioDAO = new ScenarioDAO();

        
        private ICampagneDAO campagneDAO = new CampagneDAO();

        
        private IConversationDAO conversationDAO = new ConversationDAO();

        /// <summary>
        /// Constructeur par défaut.
        /// </summary>
        public ChatBotManager()
        {
        }

        
        private static ChatBotManager instance;

        /// <summary>
        /// Propriété pour accéder à l'instance unique (singleton) du ChatBotManager.
        /// </summary>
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

        /// <summary>
        /// Déclenche une campagne en créant les conversations et en envoyant la première question.
        /// </summary>
        /// <param name="scenario">Le scénario utilisé pour la campagne.</param>
        /// <param name="prospects">La liste des prospects ciblés.</param>
        /// <param name="nomCampagne">Le nom de la campagne.</param>
        public async void DeclencherCampagne(Scenario scenario, List<Prospect> prospects, string nomCampagne)
        {
            string question = scenario.questionInitiale.ObtenirMessageFormateAvecPossibilites();
            foreach (Prospect prospect in prospects)
            {
                
                await this.campagneDAO.CreerCampagneAvecConversations(scenario, prospect, nomCampagne);

                // Récupérer la conversation en cours pour ce prospect
                Conversation? conversation = await conversationDAO.RecupererConversationProspect(prospect.idProspect);

                
                await conversationDAO.InsererMessageChatBot(question, conversation);

                if (conversation != null)
                {
                    // Insérer la première question dans la conversation
                    await conversationDAO.InsererMessageChatBot(questionInitiale, conversation);

                    // Envoyer la question initiale au prospect
                    messageAdapteur.EnvoyerMessage(nomCampagne, questionInitiale, prospect);
                }
            }
        }

        /// <summary>
        /// Traite les réponses des prospects en les récupérant via l'adaptateur de message.
        /// </summary>
        private async void RecupererReponses()
        {

            List<(Prospect, Message)> coupleMessageProspect = await messageAdapteur.RecupererMessage();

            foreach (var (prospect, message) in coupleMessageProspect)
            {
                if(prospect != null && message != null)
                {
                    await GererReponses(prospect, message.contenu);
                }
               
                this.messageAdapteur.EnvoyerMessage(question, prospect);
            }
        }

        /// <summary>
        /// Traite la réponse d'un prospect à une question.
        /// </summary>
        /// <param name="prospect">Le prospect ayant répondu.</param>
        /// <param name="message">Le message de réponse du prospect.</param>
        public async void RecevoirReponse(Prospect prospect, string message)
        {
            // Récupérer la conversation en cours pour le prospect
            Conversation conversationEncours = await RecupererConversation(prospect.idProspect);

            // Parser la réponse reçue
            string reponse = parser.ParseReponse(message);
            await conversationDAO.InsererMessageProspect(reponse, conversationEncours);


            Question actuelle = conversationEncours.questionActuelle;

            
            

            // Déterminer la question suivante
            Question questionSuivante = new Question();
            string questionSuivanteMessage;

            try
            {
                
                
                // Récupérer la question suivante en fonction de la réponse
                questionSuivante = chatBot.RecupererQuestionSuivante(actuelle, reponse);
                questionSuivanteMessage = questionSuivante.ObtenirMessageFormateAvecPossibilites();

                // Mettre à jour la question actuelle de la conversation
                await conversationDAO.MettreAJourQuestionActuelle(conversationEncours, questionSuivante);
            }
            catch (ExceptionFinScenario)
            {
                // Si le scénario est terminé, envoyer un message de fin
                questionSuivanteMessage = "Merci pour votre participation. À bientôt !";
            }

            // Insérer le message de la prochaine question dans la conversation
            await conversationDAO.InsererMessageChatBot(questionSuivanteMessage, conversationEncours);

            // Envoyer la prochaine question au prospect
            messageAdapteur.EnvoyerMessage(questionSuivanteMessage, prospect);
        }

        /// <summary>
        /// Récupère une conversation en cours pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">L'ID du prospect.</param>
        /// <returns>La conversation en cours.</returns>
        private async Task<Conversation> RecupererConversation(int idProspect)
        {
            
            Conversation conversation = await conversationDAO.RecupererConversationProspect(idProspect);
            return conversation;
        }

        
        /// <summary>
        /// Récupère tous les scénarios disponibles.
        /// </summary>
        /// <returns>Une liste de tous les scénarios.</returns>
        public async Task<List<Scenario>> RecupererTousScenarios()
        {
            List<Scenario> scenarios = await scenarioDAO.RecupererTousScenarios();
            return scenarios;
        }
    }
}
