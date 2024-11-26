using Moq;
using Serveur.Model.Prospects;

namespace TestsUnitaires
{
    public class TestsProspectsServeur
    {
        private readonly Mock<IProspectDAOServeur> _prospectDAOMock;
        private readonly ProspectManager _prospectManager;

        public TestsProspectsServeur()
        {
            _prospectDAOMock = new Mock<IProspectDAOServeur>();
            _prospectManager = ProspectManager.Instance;

            // Injecter le mock dans le singleton pour les tests
            _prospectManager.SetProspectDAO(_prospectDAOMock.Object);
        }

        [Fact]
        public async Task RecupererTousProspects_DoitRetournerDesProspects_LorsqueDesProspectsExistent()
        {
            // Arrange (Préparation des données)
            var prospectsAttendus = new List<Prospect>
            {
                new Prospect(1, "Jean", "Dupont", "123456789", DateTime.Now, "", "", "", Statut.NON_CONTACTE),
                new Prospect(2, "Marie", "Durand", "987654321", DateTime.Now, "", "", "", Statut.ACCEPTE)
            };

            _prospectDAOMock.Setup(dao => dao.RécupererTousProspects())
                            .ReturnsAsync(prospectsAttendus);

            // Act (Exécution de la méthode)
            var result = await _prospectManager.RecupererTousProspects();

            // Assert (Vérification des résultats)
            Assert.NotNull(result);
            Assert.Equal(prospectsAttendus.Count, result.Count());
            Assert.Equal(prospectsAttendus, result);
        }

        [Fact]
        public async Task RecupererTousProspects_DoitRetournerUneListeVide_LorsquAucunProspectNExiste()
        {
            // Arrange (Préparer une liste vide)
            var prospectsAttendus = new List<Prospect>();

            _prospectDAOMock.Setup(dao => dao.RécupererTousProspects())
                            .ReturnsAsync(prospectsAttendus);

            // Act
            var result = await _prospectManager.RecupererTousProspects();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task RecupererTousProspects_DoitLancerUneException_LorsquUneErreurDeBaseDeDonneesSurvient()
        {
            // Arrange (Préparation pour simuler une erreur)
            _prospectDAOMock.Setup(dao => dao.RécupererTousProspects())
                            .ThrowsAsync(new Exception("Erreur de base de données"));

            // Act & Assert (Exécution et vérification de l'exception)
            await Assert.ThrowsAsync<Exception>(async () => await _prospectManager.RecupererTousProspects());
        }
    }
}