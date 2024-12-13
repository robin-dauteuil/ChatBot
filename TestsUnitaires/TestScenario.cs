using Serveur.Model.Conversations.ExceptionConversation;
using Serveur.Model.Scenarios;
using System;
using Xunit;

namespace TestsUnitaires
{
    public class TestScenario
    {
        [Fact]
        public void PasserQuestionSuivante_AvecReponseValide_RetourneProchaineQuestion()
        {
            // Arrange
            var questionInitiale = new Question("Quelle est votre saison préférée ?");
            var questionSuivante = new Question("Pourquoi cette saison ?");
            var reponse = new Reponse("HIVER", new EtatReponse());

            questionInitiale.AjouterTransition(reponse, questionSuivante);

            var scenario = new Scenario(1, "Saison Préférée", questionInitiale, DateTime.Now);

            // Act
            var resultat = scenario.PasserQuestionSuivante("HIVER");

            // Assert
            Assert.Equal(questionSuivante, resultat);
        }

        [Fact]
        public void PasserQuestionSuivante_AvecReponseNonValide_RetourneQuestionInitiale()
        {
            // Arrange
            var questionInitiale = new Question("Quelle est votre destination de vacances préférée ?");
            var questionSuivante = new Question("Pourquoi cette destination ?");
            var reponse = new Reponse("Plage", new EtatReponse());

            questionInitiale.AjouterTransition(reponse, questionSuivante);

            var scenario = new Scenario(2, "Vacances", questionInitiale, DateTime.Now);

            // Act
            var exception = Assert.Throws<ExceptionFinScenario>(() => scenario.PasserQuestionSuivante("Montagne"));

            // Assert
            Assert.NotNull(exception);
        }

        [Fact]
        public void PasserQuestionSuivante_SansTransitions_RetourneException()
        {
            // Arrange
            var questionInitiale = new Question("Quel est votre plat préféré ?");
            var scenario = new Scenario(3, "Cuisine", questionInitiale, DateTime.Now);

            // Act & Assert
            var exception = Assert.Throws<ExceptionFinScenario>(() => scenario.PasserQuestionSuivante("Pizza"));
            Assert.NotNull(exception);
        }

        [Fact]
        public void Scenario_CreationInitiale_AssigneCorrectementLesValeurs()
        {
            // Arrange
            var questionInitiale = new Question("Quelle est votre couleur préférée ?");
            var dateModification = DateTime.Now;

            // Act
            var scenario = new Scenario(4, "Couleurs", questionInitiale, dateModification);

            // Assert
            Assert.Equal(4, scenario.id);
            Assert.Equal("Couleurs", scenario.nom);
            Assert.Equal(questionInitiale, scenario.questionInitiale);
            Assert.Equal(dateModification, scenario.dateModification);
        }
    }
}
