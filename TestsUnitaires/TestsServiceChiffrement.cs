using Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestsUnitaires
{
    public class TestsServiceChiffrement
    {
        [Fact]
        public void Chiffrer_Dechiffrer_RetourneTexteOriginal()
        {
            // Arrange
            string texteOriginal = "Message secret";
            string cle = "1234567890";

            // Act
            string texteChiffre = ServiceChiffrement.Chiffrer(texteOriginal, cle);
            string texteDechiffre = ServiceChiffrement.Dechiffrer(texteChiffre, cle);

            // Assert
            Assert.Equal(texteOriginal, texteDechiffre);
        }

        [Fact]
        public void Chiffrer_CleIncorrecte_ProvoqueExceptionLorsDeDechiffrement()
        {
            // Arrange
            string texteOriginal = "Message secret";
            string cleCorrecte = "1234567890";
            string cleIncorrecte = "0987654321";

            // Act
            string texteChiffre = ServiceChiffrement.Chiffrer(texteOriginal, cleCorrecte);

            // Assert
            Assert.Throws<System.Security.Cryptography.CryptographicException>(() =>
            {
                ServiceChiffrement.Dechiffrer(texteChiffre, cleIncorrecte);
            });
        }

        [Fact]
        public void HashSHA256_RetourneHachageAttendu()
        {
            // Arrange
            string texte = "test";
            string hachageAttendu = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08";

            // Act
            string hachage = ServiceChiffrement.HashSHA256(texte);

            // Assert
            Assert.Equal(hachageAttendu, hachage);
        }

        [Fact]
        public void GenererCle_RetourneCleUniquePourChaqueEntree()
        {
            // Arrange
            string cle1 = "1234567890";
            string cle2 = "0987654321";

            // Act
            var resultatCle1 = typeof(ServiceChiffrement)
                .GetMethod("GenererCle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                ?.Invoke(null, new object[] { cle1 });

            var resultatCle2 = typeof(ServiceChiffrement)
                .GetMethod("GenererCle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                ?.Invoke(null, new object[] { cle2 });

            // Assert
            Assert.NotNull(resultatCle1);
            Assert.NotNull(resultatCle2);
            Assert.NotEqual(resultatCle1, resultatCle2);
        }

        
    }
}
