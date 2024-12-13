using Serveur.Model.Conversations.ExceptionConversation;
using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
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
            var rouge = new Question("Pourquoi Rouge ?");
            var bleu = new Question("Pourquoi Bleu ?");
            question.AjouterTransition(new Reponse("Rouge", new EtatReponse()), rouge);
            question.AjouterTransition(new Reponse("Bleu", new EtatReponse()), bleu);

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
            questionInitiale.AjouterTransition(new Reponse("Pomme", new EtatReponse()), questionSuivante);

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
            question.AjouterTransition(new Reponse("Sport", new EtatReponse()), new Question("Pourquoi le sport ?"));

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
            questionInitiale.AjouterTransition(new Reponse("TOUTES", new EtatReponse()), questionSuivante);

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
            var exception = Assert.Throws<ExceptionReponseStop>(() => question.PasserSuivante("STOP"));
            Assert.NotNull(exception);
        }

        [Fact]
        public void AjouterTransition_ReponseAjouteeAvecSucces()
        {
            // Arrange
            var question = new Question("Test de transition");
            var questionSuivante = new Question("Transition réussie");

            // Act
            question.AjouterTransition(new Reponse("Oui", new EtatReponse()), questionSuivante);

            // Assert
            Assert.Contains(new Reponse("Oui", new EtatReponse()), question.transitions.Keys);
            Assert.Equal(questionSuivante, question.transitions[new Reponse("Oui", new EtatReponse())]);
        }

        [Fact]
        public void AjouterTransition_DoublonReponse_LanceException()
        {
            // Arrange
            var question = new Question("Test de doublons");
            var questionSuivante = new Question("Transition réussie");
            question.AjouterTransition(new Reponse("Oui", new EtatReponse()), questionSuivante);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => question.AjouterTransition(new Reponse("Oui", new EtatReponse()), new Question("Autre transition")));
        }
    }
}
