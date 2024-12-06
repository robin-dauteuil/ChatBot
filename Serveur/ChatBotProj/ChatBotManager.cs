using Serveur.ChatBotProj;
using Serveur.ChatBotProj.Data;
using Serveur.Data;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Conversations.ExceptionConversation;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Classe principale de gestion du chatbot.
    /// Responsable de la coordination entre les scénarios, les campagnes, les conversations et les échanges avec les prospects.
    /// </summary>
    internal class ChatBotManager
    {
        private static ChatBotManager instance;
        private readonly IScenarioDAO scenarioDAO = new ScenarioDAO();
        private readonly ICampagneDAO campagneDAO = new CampagneDAO();
        private readonly IConversationDAO conversationDAO = new ConversationDAO();
        private readonly IMessageAdapteur messageAdapteur = new MessageMailAdapteur();
        private readonly IParser parser = new Parser();
        private readonly ChatBot chatBot = new ChatBot();
        private ProspectManager prospectManager;


        /// <summary>
        /// Constructeur privé pour empêcher l'instanciation directe (Singleton).
        /// </summary>
        private ChatBotManager()
        {
            _ = StartPeriodicTask(); // Démarre la tâche périodique
            prospectManager = new ProspectManager();
        }

        /// <summary>
        /// Instance unique du ChatBotManager (Singleton).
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

        /// <summary>
        /// Déclenche une campagne en créant les conversations et en envoyant la première question.
        /// </summary>
        /// <param name="scenario">Le scénario utilisé pour la campagne.</param>
        /// <param name="prospects">La liste des prospects ciblés.</param>
        /// <param name="nomCampagne">Le nom de la campagne.</param>
        public async void DeclencherCampagne(Scenario scenario, List<Prospect> prospects, string nomCampagne)
        {
            string questionInitiale = scenario.questionInitiale.ObtenirMessageFormateAvecPossibilites();

            foreach (Prospect prospect in prospects)
            {

                await conversationDAO.TerminerConversation(prospect.idProspect);

                prospect.statut = Statut.EN_COURS;

                await prospectManager.MettreAJourStatutProspect(prospect);
                // Création des conversations associées à la campagne
                await campagneDAO.CreerCampagneAvecConversations(scenario, prospect, nomCampagne);

                // Récupérer la conversation en cours
                ApiReponse apiReponse = await conversationDAO.RecupererConversationProspectEnCours(prospect.idProspect);
                var conversation = apiReponse.Data as Conversation;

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
               
            }
        }


        /// <summary>
        /// Traite la réponse d'un prospect à une question.
        /// </summary>
        /// <param name="prospect">Le prospect ayant répondu.</param>
        /// <param name="message">Le message de réponse du prospect.</param>
        /// /// <remarks>
        /// Cette méthode gère plusieurs cas : 
        /// - Transition normale vers la prochaine question.
        /// - Fin du scénario si aucune transition n'est disponible.
        /// - Désinscription si le prospect envoie "STOP".
        /// </remarks>
        public async Task GererReponses(Prospect prospect, string message)
        {



            string messageSuivant;
            string sujet = "Campagne en cours";
            Conversation conversation = new Conversation();

            try
            {
                // Récupérer la conversation en cours
                conversation = await RecupererConversation(prospect.idProspect);

                await conversationDAO.InsererMessageProspect(message, conversation);
                string reponse = parser.ParseReponse(message);

                Question actuelle = conversation.questionActuelle;

                EtatReponse etat = actuelle.ObtenirEtatReponse(reponse).Value;
                MettreAJourStatutProspect(prospect, etat);

                Question questionSuivante = chatBot.RecupererQuestionSuivante(conversation.questionActuelle, reponse);
                messageSuivant = questionSuivante.ObtenirMessageFormateAvecPossibilites();

                
                MettreAJourQuestionActuelle(conversation, questionSuivante);

                sujet = await campagneDAO.RecupererNomCampagneDepuisConversation(conversation.id);
                   

            }
            catch (ExceptionFinScenario)
            {
                // Gérer la fin du scénario
                messageSuivant = "Merci pour votre participation. À bientôt !";
                sujet = "Fin de campagne";

                // Terminer la conversation et mettre à jour le statut du prospect
                await conversationDAO.TerminerConversation(prospect.idProspect);

            }
            catch (ExceptionReponseStop)
            {
                // Gérer la réponse "STOP";
                messageSuivant = "Vous avez choisi de ne plus recevoir de messages";
                sujet = "Désinscription";

                await conversationDAO.TerminerConversation(prospect.idProspect);
                await prospectManager.AjouterListeNoireProspect(prospect.idProspect);

            }

            await conversationDAO.InsererMessageChatBot(messageSuivant, conversation);
            // Envoyer le message au prospect
            messageAdapteur.EnvoyerMessage(sujet, messageSuivant, prospect);

            await VerifierSiReponseAttendue(conversation, prospect);
                        
        }

        private void MettreAJourStatutProspect(Prospect prospect, EtatReponse etat)
        {
            if(chatBot.MettreAJourStatutSiNecessaire(etat, prospect))
            prospectManager.MettreAJourStatutProspect(prospect);
        }

        private async void MettreAJourQuestionActuelle(Conversation conversation, Question questionSuivante)
        {
            // Mettre à jour la question actuelle de la conversation
            await conversationDAO.MettreAJourQuestionActuelle(conversation, questionSuivante);
            conversation.questionActuelle = questionSuivante;
        }


        /// <summary>
        /// Récupère une conversation en cours pour un prospect donné.
        /// </summary>
        /// <param name="idProspect">L'ID du prospect.</param>
        /// <returns>La conversation en cours.</returns>
        private async Task<Conversation> RecupererConversation(int idProspect)
        {
            ApiReponse apiReponse = await conversationDAO.RecupererConversationProspectEnCours(idProspect);
            return apiReponse.Data as Conversation;
        }

        /// <summary>
        /// Récupère tous les scénarios disponibles.
        /// </summary>
        /// <returns>Liste des scénarios disponibles.</returns>
        public async Task<List<Scenario>> RecupererTousScenarios()
        {
            return await scenarioDAO.RecupererTousScenarios();
        }


        /// <summary>
        /// Tâche périodique pour récupérer automatiquement les réponses toutes les X minutes.
        /// </summary>
        private async Task StartPeriodicTask()
        {
            while (true)
            {
                try
                {
                    RecupererReponses();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de la récupération des réponses : {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromMinutes(1)); // Attendre 15 minutes
            }
        }


        private async Task VerifierSiReponseAttendue(Conversation conversation, Prospect prospect)
        {
            if(!await this.conversationDAO.VerifierSiReponseAttendue(conversation))
            {
                await conversationDAO.TerminerConversation(prospect.idProspect);
            }
        }
    }
}
