using Client.Model.Prospectss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestsUnitaires
{
    public class TestsProspectsClient
    {
        [Fact]
        public void TestProspects_Constructeur_ListeVide()
        {
            // Act
            Prospects prospects = new Prospects();

            // Assert
            Assert.Empty(prospects.listeProspects);
        }

        [Fact]
        public void TestProspects_AjouterProspect_AjouteProspectALaListe()
        {
            // Arrange
            Prospects prospects = new Prospects();
            Prospect prospect = new Prospect(1, "Dupont", "Jean", "0123456789", DateTime.Now);

            // Act
            prospects.AjouterProspect(prospect);

            // Assert
            Assert.Contains(prospect, prospects.listeProspects);
        }

        [Fact]
        public void TestProspects_SetProspects_RemplaceListeProspects()
        {
            // Arrange
            Prospects prospects = new Prospects();
            List<Prospect> nouvelleListe = new List<Prospect>()
            {
                new Prospect(1, "Dupont", "Jean", "0123456789", DateTime.Now),
                new Prospect(2, "Durand", "Pierre", "9876543210", DateTime.Now)
            };

            // Act
            prospects.SetProspects(nouvelleListe);

            // Assert
            Assert.Equal(nouvelleListe, prospects.listeProspects);
        }

        [Fact]
        public void TestProspects_SetProspects_ListeNull_ListeVide()
        {
            // Arrange
            Prospects prospects = new Prospects();

            // Act
            prospects.SetProspects(null);

            // Assert
            Assert.Empty(prospects.listeProspects);
        }

        [Fact]
        public void TestProspects_AjouterProspect_PlusieursProspects()
        {
            // Arrange
            Prospects prospects = new Prospects();
            Prospect prospect1 = new Prospect(1, "Dupont", "Jean", "0123456789", DateTime.Now);
            Prospect prospect2 = new Prospect(2, "Durand", "Pierre", "9876543210", DateTime.Now);

            // Act
            prospects.AjouterProspect(prospect1);
            prospects.AjouterProspect(prospect2);

            // Assert
            Assert.Equal(2, prospects.listeProspects.Count);
            Assert.Contains(prospect1, prospects.listeProspects);
            Assert.Contains(prospect2, prospects.listeProspects);
        }

        [Fact]
        public void TestProspects_SetProspects_MemeReference()
        {
            // Arrange
            Prospects prospects = new Prospects();
            List<Prospect> nouvelleListe = prospects.listeProspects; // Même référence

            // Act
            prospects.SetProspects(nouvelleListe);

            // Assert
            Assert.Empty(prospects.listeProspects); // La liste doit être vide après SetProspects
        }
    }
}
