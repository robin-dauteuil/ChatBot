using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatBot
{
    internal class ChatBotManager
    {

        private static Scenario scenario;

        public static Scenario Scenario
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

        public void InitierConversation(Scenario scenario, List<Prospect> prospects)
        {
            string question = scenario.QuestionInitiale.Message;
            foreach (Prospect prospect in prospects)
            {
                this.messageAdapteur.EnvoyerMessage(question, prospect);
            }
            
        }



        public void RecevoirReponse(Prospect prospect, string message)
        {

            ENUM_REPONSES response = parser.ConvertMessageToResponse(message);
            string questionSuivante = chatBot.RecupererQuestionSuivante(ChatBotManager.Scenario, response);

            messageAdapteur.EnvoyerMessage(questionSuivante, prospect);

        }


        public Scenario RecupererSneario(Prospect prospect)
        {
            throw new NotImplementedException();
        }




        private void InitScenario()
        {
            ChatBotManager.scenario = new Scenario();

            Prospect prospect1 = new Prospect { prenom = "Jean" };

            List<Prospect> prospects = new List<Prospect> { prospect1 };

            // Création des questions
            Question question1 = new Question { Message = " \r\n\"Estimer gratuitement votre bien à Dijon avez vous une idée de combien vaut votre bien ?" };
            Question question2 = new Question { Message = "{Prénom}, avez-vous une idée de combien vaut votre bien ? Répondez par \"oui\" pour commencer l'estimation." };
            Question question3 = new Question { Message = "Parfait : quelle est l'adresse de votre bien ?" };
            Question question4 = new Question { Message = "Quelle est la superficie en m2 ? (Vous pouvez donner une approximation)" };
            Question question5 = new Question { Message = "Envisagez-vous de vendre votre bien dans les prochains mois ?" };
            Question questionFinale = new Question { Message = "Très bien, nous reviendrons vers vous très vite avec une estimation." };

            ChatBotManager.scenario.QuestionInitiale = question1;

            // Ajouter les transitions pour chaque question
            question1.AjouterTransition(ENUM_REPONSES.OUI, question2); // Si l'utilisateur a répondu "oui"
            question2.AjouterTransition(ENUM_REPONSES.OUI, question3); // Si l'utilisateur a répondu "oui"
            question3.AjouterTransition(ENUM_REPONSES.TOUTES, question4); // Poursuit à la prochaine question après avoir répondu
            question4.AjouterTransition(ENUM_REPONSES.TOUTES, question5); // Poursuit à la prochaine question
            question5.AjouterTransition(ENUM_REPONSES.OUI, questionFinale); // L'utilisateur envisage de vendre
            question5.AjouterTransition(ENUM_REPONSES.NON, questionFinale); // L'utilisateur ne souhaite pas vendre pour l'instant
        }
    }
}
