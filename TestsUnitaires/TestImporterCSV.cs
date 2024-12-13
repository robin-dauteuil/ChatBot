using Client.Exceptions;
using Client.Model.ImportFichier;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace TestsUnitaires
{
    public class TestImporterCSV
    {
        private readonly FichierCSVImporteur _importeur = new FichierCSVImporteur();
        private readonly string _testDirectory = "TestFiles";

        public TestImporterCSV()
        {
            if (!Directory.Exists(_testDirectory))
                Directory.CreateDirectory(_testDirectory);
        }

        [Fact]
        public void ImporterFichier_EnTetesManquants_ThrowsFormatException()
        {
            // Arrange
            string chemin = Path.Combine(_testDirectory, "testEnTetesManquants.csv");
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
            string chemin = Path.Combine(_testDirectory, "testNumeroInvalide.csv");
            File.WriteAllText(chemin, "Nom,Prenom,Telephone\nDoe,John,12345");

            // Act & Assert
            var exception = Assert.Throws<ExceptionNumTel>(() =>
                _importeur.ImporterFichier(chemin, "SourceTest")
            );
            Assert.Contains("Le numéro de téléphone ne respecte pas", exception.Message);

            // Cleanup
            File.Delete(chemin);
        }

        [Fact]
        public void ImporterFichier_ToutesColonnesPresentes_ImporteProspectCorrectement()
        {
            // Arrange
            string chemin = Path.Combine(_testDirectory, "testToutesColonnes.csv");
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
            string chemin = Path.Combine(_testDirectory, "testColonnesInsuffisantes.csv");
            File.WriteAllText(chemin, "Nom,Telephone\nDoe,John");

            // Act & Assert
            var exception = Assert.Throws<FormatException>(() =>
                _importeur.ImporterFichier(chemin, "SourceTest")
            );
            Assert.Contains("Le fichier contient une ligne avec un nombre de colonnes insuffisant", exception.Message);

            // Cleanup
            File.Delete(chemin);
        }

        [Fact]
        public void ImporterFichier_Doublons_NumeroUnique_RetourneUnSeulProspect()
        {
            // Arrange
            string chemin = Path.Combine(_testDirectory, "testDoublons.csv");
            File.WriteAllText(chemin, "Nom,Prenom,Telephone\nDoe,John,0123456789\nSmith,Jane,0123456789");

            // Act
            var result = _importeur.ImporterFichier(chemin, "SourceTest");

            // Assert
            Assert.Single(result);
            Assert.Equal("Doe", result[0].nom); // Le premier est conservé
            Assert.Equal("0123456789", result[0].telephone);

            // Cleanup
            File.Delete(chemin);
        }

        [Fact]
        public void ImporterFichier_EmailsInvalides_IgnoreEmail()
        {
            // Arrange
            string chemin = Path.Combine(_testDirectory, "testEmailInvalide.csv");
            File.WriteAllText(chemin, "Nom,Prenom,Telephone,Mail\nDoe,John,0123456789,invalid-email");

            // Act
            var result = _importeur.ImporterFichier(chemin, "SourceTest");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Null(result[0].mail); // Email invalide ignoré

            // Cleanup
            File.Delete(chemin);
        }

        public void Dispose()
        {
            // Nettoyer le répertoire de test après exécution
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }
    }
}
