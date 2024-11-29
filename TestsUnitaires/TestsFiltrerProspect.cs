using Client.Model.Prospectss;
using Client.Model.Prospectss.FiltreProspect;
using Client.VueModel.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestsUnitaires
{
    public class TestsFiltrerProspect
    {
        private FiltreurProspect filtreurProspect = new FiltreurProspect();

        private List<ProspectVM> ObtenirProspectsMock()
        {
            return new List<ProspectVM>
            {
                new ProspectVM(new Prospect(1, "Doe", "John", "1234567890", DateTime.Parse("2023-01-01"), "123 Street", "12345", "john@example.com", Statut.NON_CONTACTE)),
                new ProspectVM(new Prospect(2, "Smith", "Jane", "0987654321", DateTime.Parse("2023-05-01"), "456 Avenue", "67890", "jane@example.com", Statut.LISTE_NOIRE)),
                new ProspectVM(new Prospect(3, "Brown", "Charlie", "5555555555", DateTime.Parse("2023-03-15"), "789 Boulevard", "54321", "charlie@example.com", Statut.ACCEPTE)),
            };
        }

        [Fact]
        public async Task Filtrer_ParSources_RetourneProspectsFiltres()
        {
            // Arrange
            var prospects = new List<ProspectVM>
            {
                new ProspectVM(new Prospect { nom = "John", dateImport = new DateTime(2023, 1, 1) }),
                new ProspectVM(new Prospect { nom = "Jane", dateImport = new DateTime(2023, 1, 5) }),
                new ProspectVM(new Prospect { nom = "Jake", dateImport = new DateTime(2023, 2, 1) }),
            };

            var filtre = new FiltresProspects
            {
                dateDebut = new DateTime(2023, 1, 1),
                dateFin = new DateTime(2023, 1, 31)
            };

            var filtreur = new FiltreurProspect();

            // Act
            var result = await filtreur.Filtrer(prospects, filtre);

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task Filtrer_ParDateImport_RetourneProspectsDansIntervalle()
        {
            // Arrange
            var prospects = new List<ProspectVM>
            {
                new ProspectVM(new Prospect { nom = "John", dateImport = new DateTime(2023, 1, 1) }),
                new ProspectVM(new Prospect { nom = "Jane", dateImport = new DateTime(2023, 1, 5) }),
                new ProspectVM(new Prospect { nom = "Jake", dateImport = new DateTime(2023, 2, 1) }),
            };

            var filtre = new FiltresProspects
            {
                dateDebut = new DateTime(2023, 1, 1),
                dateFin = new DateTime(2023, 1, 31)
            };

            var filtreur = new FiltreurProspect();

            // Act
            var result = await filtreur.Filtrer(prospects, filtre);

            // Assert
            Assert.Equal(2, result.Count); // On s'attend à deux prospects
        }

        [Fact]
        public async Task Filtrer_ParStatutListeNoire_RetourneUniquementListeNoire()
        {
            // Arrange
            var prospects = ObtenirProspectsMock();
            var filtres = new FiltresProspects
            {
                voirListeNoire = true,
                voirSansListeNoire = false
            };

            // Act
            var result = await filtreurProspect.Filtrer(prospects, filtres);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Smith", result.First().nom);
        }

        [Fact]
        public async Task Rechercher_ParNomEtPrenom_RetourneProspectsCorrespondants()
        {
            // Arrange
            var prospects = ObtenirProspectsMock();
            var recherche = "John Doe";

            // Act
            var result = await filtreurProspect.Rechercher(prospects, recherche);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Doe", result.First().nom);
            Assert.Equal("John", result.First().prenom);
        }

        [Fact]
        public async Task Rechercher_ParTelephone_RetourneProspect()
        {
            // Arrange
            var prospects = ObtenirProspectsMock();
            var recherche = "123";

            // Act
            var result = await filtreurProspect.Rechercher(prospects, recherche);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Doe", result.First().nom);
        }
    }
}
