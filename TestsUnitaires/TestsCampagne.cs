using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Client.Model.Campagness;

namespace TestsUnitaires
{
    public class TestsCampagne
    {
        [Fact]
        public void TestCampagne_Constructeur_ProprietesCorrectes()
        {
            // Arrange
            int id = 1;
            string nom = "Campagne Test";
            DateTime dateDebut = DateTime.Now;

            // Act
            Campagne campagne = new Campagne(id, nom, dateDebut);

            // Assert
            Assert.Equal(id, campagne.id);
            Assert.Equal(nom, campagne.nom);
            Assert.Equal(dateDebut, campagne.dateDebut);
        }

        [Fact]
        public void TestCampagne_Nom_Modification()
        {
            // Arrange
            Campagne campagne = new Campagne(1, "Campagne Test", DateTime.Now);

            // Act
            campagne.nom = "Nouveau nom";

            // Assert
            Assert.Equal("Nouveau nom", campagne.nom);
        }

        [Fact]
        public void TestCampagne_DateDebut_Modification()
        {
            // Arrange
            Campagne campagne = new Campagne(1, "Campagne Test", DateTime.Now);
            DateTime nouvelleDate = DateTime.Now.AddDays(7);

            // Act
            campagne.dateDebut = nouvelleDate;

            // Assert
            Assert.Equal(nouvelleDate, campagne.dateDebut);
        }
        [Fact]
        public void TestCampagne_Nom_ValeurNull_NeModifiePasLeNom()
        {
            // Arrange
            Campagne campagne = new Campagne(1, "Campagne Test", DateTime.Now);

            // Act
            campagne.nom = null;

            // Assert
            Assert.Equal("Campagne Test", campagne.nom); // Le nom ne doit pas être modifié
        }

        [Fact]
        public void TestCampagne_Nom_ValeurVide_NeModifiePasLeNom()
        {
            // Arrange
            Campagne campagne = new Campagne(1, "Campagne Test", DateTime.Now);

            // Act
            campagne.nom = "";

            // Assert
            Assert.Equal("Campagne Test", campagne.nom); // Le nom ne doit pas être modifié
        }
    }
}
