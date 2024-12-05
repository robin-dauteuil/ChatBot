using Serveur.Model.Scenarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            questionInitiale.AjouterTransition("HIVER", questionSuivante);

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
            questionInitiale.AjouterTransition("Plage", questionSuivante);

            var scenario = new Scenario(2, "Vacances", questionInitiale, DateTime.Now);

            // Act
            var resultat = scenario.PasserQuestionSuivante("Montagne");

            // Assert
            Assert.Equal(questionInitiale, resultat);
        }
    }
}
