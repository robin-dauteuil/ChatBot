using Serveur.ChatBotProj.ExceptionChatBot;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestsUnitaires
{
    public class TestsQuestion
    {

        [Fact]
        public void ObtenirMessageFormateAvecPossibilites_AvecTransitions_RetourneMessageAvecReponses()
        {
            // Arrange
            var question = new Question("Quelle est votre couleur préférée ?");
            question.AjouterTransition("Rouge", new Question("Pourquoi Rouge ?"));
            question.AjouterTransition("Bleu", new Question("Pourquoi Bleu ?"));

            // Act
            string resultat = question.ObtenirMessageFormateAvecPossibilites();

            // Assert
            Assert.Contains("Quelle est votre couleur préférée ?", resultat);
            Assert.Contains("Réponses possibles : Rouge, Bleu", resultat);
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
            var resultat = questionInitiale.PasserSuivante("Pomme");

            // Assert
            Assert.Equal(questionSuivante, resultat);
        }

        [Fact]
        public void PasserSuivante_SansTransitionPourReponse_RetourneQuestionActuelle()
        {
            // Arrange
            var question = new Question("Quel est votre passe-temps préféré ?");
            question.AjouterTransition("Sport", new Question("Pourquoi le sport ?"));

            // Act
            var resultat = question.PasserSuivante("Musique");

            // Assert
            Assert.Equal(question, resultat);
        }

        [Fact]
        public void PasserSuivante_AvecTransitionTOUTES_RetourneProchaineQuestion()
        {
            // Arrange

            var questionInitiale = new Question("Choisissez un animal.");
            var questionSuivante = new Question("Pourquoi cet animal ?");
            questionInitiale.AjouterTransition("TOUTES", questionSuivante);

            // Act
            var resultat = questionInitiale.PasserSuivante("Chat");

            // Assert
            Assert.Equal(questionSuivante, resultat);
        }

        [Fact]
        public void PasserSuivante_StopReponse_LanceExceptionFinScenario()
        {
            // Arrange
            var question = new Question("Voulez-vous continuer ?");

            // Act & Assert
            Assert.Throws<ExceptionFinScenario>(() => question.PasserSuivante("STOP"));
        }
    }
}
