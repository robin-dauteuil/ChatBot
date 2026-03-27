using Serveur.Data;
using Serveur.Model.Campagnes;
using Serveur.Model.Conversations;
using Serveur.Model.Conversations.ExceptionConversation;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using Serveur.Ressources;
using System.Globalization;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Classe principale de gestion du chatbot.
    /// Responsable de la coordination entre les scénarios, les campagnes, les conversations et les échanges avec les prospects.
    /// </summary>
    public class ChatBotManager
    {
        private static ChatBotManager instance;
        private readonly IScenarioDAO scenarioDAO;
        private readonly ICampagneDAO campagneDAO;
        private readonly IConversationDAO conversationDAO;
        private readonly IMessageAdapteur messageAdapteur;
        private readonly IParser parser = new Parser();
        private readonly ChatBot chatBot = new ChatBot();
        private ProspectManager prospectManager;


        /// <summary>
        /// Constructeur privé pour empêcher l'instanciation directe (Singleton).
        /// Démarre la récupration périodique des réponses des prospects.
        /// </summary>
        /// <param name="campagneDAO">DAO utilisé pour gérer les campagnes.</param>
        /// <param name="conversationDAO">DAO utilisé pour gérer les conversations.</param>
        /// <param name="prospectManager">Gestionnaire des prospects.</param>
        /// <param name="scenarioDAO">DAO utilisé pour gérer les scénarios.</param>
        private ChatBotManager(ICampagneDAO campagneDAO, IConversationDAO conversationDAO, IScenarioDAO scenarioDAO, ProspectManager prospectManager)
        {

            this.campagneDAO = campagneDAO;
            this.conversationDAO = conversationDAO;
            this.scenarioDAO = scenarioDAO;
            this.prospectManager = prospectManager;

            messageAdapteur = new MessageMailAdapteur(prospectManager);
            _ = StartPeriodicTask(); // Démarre la tâche périodique
           
        }

        /// <summary>
        /// Instance unique du ChatBotManager (Singleton).
        /// </summary>
        /// exception cref="InvalidOperationException">Levée si l'instance n'a pas été initialisée.</exception>
        public static ChatBotManager Instance
        {
            get
            {
                if (instance == null)
                {
                    throw new InvalidOperationException();
                }
                return instance;
            }
        }


        /// <summary>
        /// Initialise l'instance unique de ChatBotManager avec la dépendance nécessaire.
        /// </summary>
        /// <param name="campagneDAO">DAO utilisé pour gérer les campagnes.</param>
        /// <exception cref="InvalidOperationException">Levée si une instance a déjà été initialisée.</exception>
        public static void Initialize(ICampagneDAO campagneDAO, IConversationDAO conversationDAO, IScenarioDAO scenarioDAO, ProspectManager prospectManager)
        {
            if (instance != null)
            {
                throw new InvalidOperationException("ChatBotManager est déjà initialisé.");
            }
            instance = new ChatBotManager(campagneDAO, conversationDAO, scenarioDAO, prospectManager);
        }


        /// <summary>
        /// Déclenche une campagne en créant les conversations et en envoyant la première question.
        /// </summary>
        /// <param name="scenario">Le scénario utilisé pour la campagne.</param>
        /// <param name="prospects">La liste des prospects ciblés.</param>
        /// <param name="nomCampagne">Le nom de la campagne.</param>
        public async void DeclencherCampagne(Scenario scenario, List<Prospect> prospects, string nomCampagne)
        {
            List<string> questionInitiale = scenario.questionInitiale.ObtenirMessageFormateAvecReponsesPossibles();

            foreach (Prospect prospect in prospects)
            {

                await conversationDAO.TerminerConversation(prospect.idProspect);

                prospect.statut = Statut.EN_COURS;

                await prospectManager.MettreAJourStatutProspect(prospect);
                // Création des conversations associées à la campagne
                await campagneDAO.CreerCampagneAvecConversations(scenario, prospect, nomCampagne);

                // Récupérer la conversation en cours
                ApiReponse<Conversation> apiReponse = await conversationDAO.RecupererConversationProspectEnCours(prospect.idProspect);
                var conversation = apiReponse.Data;

                if (conversation != null)
                {
                    // Insérer la première question dans la conversation
                    await conversationDAO.InsererMessageChatBot(questionInitiale[0], conversation);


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

        public async Task RecevoirReponse(int idProspect, int option)
        {
            string reponse = this.RecupererReponseFromOptionId((await this.RecupererConversation(idProspect)).questionActuelle, option);
            await this.GererReponses(await prospectManager.RecupererProspectParId(idProspect), reponse);
        }


        /// <summary>
        /// récupère la réponse textuelle associée à l'option choisie par le prospect.
        /// </summary>
        /// <param name="questionActuelle"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        /// <exception cref="ExceptionReponseInvalide"></exception>
        private string RecupererReponseFromOptionId(Question questionActuelle, int option)
        {
            List<string> reponsesPossibles = questionActuelle.ObtenirReponsesPossibles();
            return reponsesPossibles.ElementAtOrDefault(option) ?? throw new ExceptionReponseInvalide();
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
        public async Task GererReponses(Prospect prospect, string reponse)
        {

            List<string> messageSuivant = new List<string>();
            string sujet = Ressources.StringsServeur.campagneEnCours;
            Conversation conversation = new Conversation();

            try
            {
                // Récupérer la conversation en cours
                conversation = await RecupererConversation(prospect.idProspect);

                await conversationDAO.InsererMessageProspect(reponse, conversation);
                //string reponse = parser.ParseReponse(message);

                Question actuelle = conversation.questionActuelle;

                EtatReponse etat = actuelle.ObtenirEtatReponse(reponse);
                MettreAJourStatutProspect(prospect, etat);

                Question questionSuivante = chatBot.RecupererQuestionSuivante(conversation.questionActuelle, reponse);
                messageSuivant = questionSuivante.ObtenirMessageFormateAvecReponsesPossibles();

                
                MettreAJourQuestionActuelle(conversation, questionSuivante);

                sujet = await campagneDAO.RecupererNomCampagneDepuisConversation(conversation.id);
                   

            }
            catch (ExceptionFinScenario)
            {
                // Gérer la fin du scénario
                messageSuivant[0] = Ressources.StringsServeur.merciParticipation;
                sujet = Ressources.StringsServeur.finCampgne;

                // Terminer la conversation et mettre à jour le statut du prospect
                await conversationDAO.TerminerConversation(prospect.idProspect);

            }
            catch (ExceptionReponseStop)
            {
                // Gérer la réponse "STOP";
                messageSuivant[0] = Ressources.StringsServeur.messageBlackList;
                sujet = Ressources.StringsServeur.desinscription;

                await conversationDAO.TerminerConversation(prospect.idProspect);
                await prospectManager.AjouterListeNoireProspect(prospect.idProspect);

            }

            await conversationDAO.InsererMessageChatBot(messageSuivant[0], conversation);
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
            ApiReponse<Conversation> apiReponse = await conversationDAO.RecupererConversationProspectEnCours(idProspect);
            return apiReponse.Data;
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
                finally 
                {
                    await Task.Delay(TimeSpan.FromMinutes(1)); // Attendre 1 minutes
                }

                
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
