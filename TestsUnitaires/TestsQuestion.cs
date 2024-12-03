using Serveur.Model.Conversations.ExceptionConversation;
using Serveur.Model.Scenarios;
using System;
using Xunit;

namespace TestsUnitaires
{
    public class TestsQuestion
    {
        [Fact]
        public void ObtenirMessageFormateAvecPossibilites_AvecTransitions_RetourneMessageAvecReponses()
        {
            // Arrange
            var question = new Question("Quelle est votre couleur préférée ?");
            question.transitions = new Dictionary<string, Question>();
            question.AjouterTransition("Rouge", new Question("Pourquoi Rouge ?"));
            question.AjouterTransition("Bleu", new Question("Pourquoi Bleu ?"));

            
            // Act
            string resultat = question.ObtenirMessageFormateAvecPossibilites();

            // Assert
            Assert.Contains("Quelle est votre couleur préférée ?", resultat);
            Assert.Contains("Réponses possibles : ROUGE, BLEU", resultat); // Les réponses sont en majuscules
        }

        [Fact]
        public void ObtenirMessageFormateAvecPossibilites_SansTransitions_RetourneMessageSeul()
        {
            // Arrange
            var question = new Question("Avez-vous un animal de compagnie ?");


            // Act
            string resultat = question.ObtenirMessageFormateAvecPossibilites();

            // Assert
            Assert.Equal("Avez-vous un animal de compagnie ?", resultat);
        }

        [Fact]
        public void PasserSuivante_AvecReponseValide_RetourneProchaineQuestion()
        {
            // Arrange
            var questionInitiale = new Question("Choisissez un fruit.");
            var questionSuivante = new Question("Pourquoi ce fruit ?");
            questionInitiale.AjouterTransition("Pomme", questionSuivante);

            

            // Act
            var resultat = questionInitiale.PasserSuivante("POMME"); // Réponse passée en majuscules

            // Assert
            Assert.Equal(questionSuivante, resultat);
        }

        [Fact]
        public void PasserSuivante_SansTransitionPourReponse_RetourneQuestionActuelle()
        {
            // Arrange
            var question = new Question("Quel est votre passe-temps préféré ?");
            question.transitions = new Dictionary<string, Question>();
            question.AjouterTransition("Sport", new Question("Pourquoi le sport ?"));
             

            // Act
            var resultat = question.PasserSuivante("Musique"); // Réponse non présente dans les transitions

            // Assert
            Assert.Equal(question, resultat);
        }

        [Fact]
        public void PasserSuivante_AvecTransitionTOUTES_RetourneProchaineQuestion()
        {
            // Arrange
            var questionInitiale = new Question("Choisissez un animal.");
            var questionSuivante = new Question("Pourquoi cet animal ?");
            questionInitiale.transitions = new Dictionary<string, Question>();
            questionInitiale.AjouterTransition("TOUTES", questionSuivante);

            // Act
            var resultat = questionInitiale.PasserSuivante("Chat"); // Réponse qui n'a pas de transition spécifique

            // Assert
            Assert.Equal(questionSuivante, resultat);
        }

        [Fact]
        public void PasserSuivante_StopReponse_LanceExceptionFinScenario()
        {
            // Arrange
            var question = new Question("Voulez-vous continuer ?");
            question.transitions = new Dictionary<string, Question>();

            // Act & Assert
            var exception = Assert.Throws<ExceptionFinScenario>(() => question.PasserSuivante("STOP"));
            Assert.NotNull(exception);
        }

        [Fact]
        public void AjouterTransition_ReponseEstConvertieEnMajuscules()
        {
            // Arrange
            var question = new Question("Test de transition");
            var questionSuivante = new Question("Transition réussie");
            question.transitions = new Dictionary<string, Question>();

            // Act
            question.AjouterTransition("oui", questionSuivante);

            // Assert
            Assert.True(question.transitions.ContainsKey("OUI")); // Vérifie que la clé est en majuscules
            Assert.Equal(questionSuivante, question.transitions["OUI"]);
        }

        [Fact]
        public void AjouterTransition_DoublonReponse_LanceException()
        {
            // Arrange
            var question = new Question("Test de doublons");
            var questionSuivante = new Question("Transition réussie");

            question.transitions = new Dictionary<string, Question>();

            // Act
            question.AjouterTransition("oui", questionSuivante);

            // Assert
            Assert.Throws<ArgumentException>(() => question.AjouterTransition("oui", new Question("Autre transition")));
        }
    }
}
