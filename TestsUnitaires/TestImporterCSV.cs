using Client.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Client.Model.ImportFichier;
using System.IO;

namespace TestsUnitaires
{
    public class TestImporterCSV
    {
        private readonly FichierCSVImporteur _importeur = new FichierCSVImporteur();

        [Fact]
        public void ImporterFichier_EnTetesManquants_ThrowsFormatException()
        {
            // Arrange
            string chemin = "testEnTetesManquants.csv";
            File.WriteAllText(chemin, "Prenom,Telephone"); // Manque "Nom"

            // Act & Assert
            var exception = Assert.Throws<FormatException>(() =>
                _importeur.ImporterFichier(chemin, "SourceTest")
            );
            Assert.Contains("Les en-têtes obligatoires sont manquants", exception.Message);

            // Cleanup
            File.Delete(chemin);
        }

        [Fact]
        public void ImporterFichier_NumeroInvalide_ThrowsExceptionNumTel()
        {
            // Arrange
            string chemin = "testNumeroInvalide.csv";
            File.WriteAllText(chemin, "Nom,Prenom,Telephone\nDoe,John,12345");

            // Act & Assert
            var exception = Assert.Throws<ExceptionNumTel>(() =>
                _importeur.ImporterFichier(chemin, "SourceTest")
            );
            Assert.Contains("n'a pas été importé car le numéro de téléphone n'est pas valide", exception.Message);

            // Cleanup
            File.Delete(chemin);
        }

        [Fact]
        public void ImporterFichier_ColonneOptionnelleAbsente_ImporteProspectCorrectement()
        {
            // Arrange
            string chemin = "testOptionnelleAbsente.csv";
            File.WriteAllText(chemin, "Nom,Prenom,Telephone\nDoe,John,0123456789");

            // Act
            var result = _importeur.ImporterFichier(chemin, "SourceTest");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Doe", result[0].nom);
            Assert.Equal("John", result[0].prenom);
            Assert.Equal("0123456789", result[0].telephone);
            Assert.Contains("SourceTest", result[0].sources);

            // Cleanup
            File.Delete(chemin);
        }

        [Fact]
        public void ImporterFichier_ToutesColonnesPresentes_ImporteProspectCorrectement()
        {
            // Arrange
            string chemin = "testToutesColonnes.csv";
            File.WriteAllText(chemin, "Nom,Prenom,Telephone,Mail,Adresse,CodePostal\n" +
                                      "Doe,John,0123456789,john@example.com,123 Street,12345");

            // Act
            var result = _importeur.ImporterFichier(chemin, "SourceTest");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Doe", result[0].nom);
            Assert.Equal("John", result[0].prenom);
            Assert.Equal("john@example.com", result[0].mail);
            Assert.Equal("123 Street", result[0].adresse);
            Assert.Equal("12345", result[0].codePostal);
            Assert.Contains("SourceTest", result[0].sources);

            // Cleanup
            File.Delete(chemin);
        }

        [Fact]
        public void ImporterFichier_LigneAvecColonnesInsuffisantes_ThrowsFormatException()
        {
            // Arrange
            string chemin = "testColonnesInsuffisantes.csv";
            File.WriteAllText(chemin, "Nom,Prenom,Telephone\nDoe,John");

            // Act & Assert
            var exception = Assert.Throws<FormatException>(() =>
                _importeur.ImporterFichier(chemin, "SourceTest")
            );
            Assert.Contains("Le fichier contient une ligne avec un nombre de colonnes insuffisant", exception.Message);

            // Cleanup
            File.Delete(chemin);
        }


    }
}
