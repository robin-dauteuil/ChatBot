using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Client.Services
{
    /// <summary>
    /// Fournit des services de chiffrement et de hachage.
    /// </summary>
    public class ServiceChiffrement
    {
        /// <summary>
        /// Génère une clé à partir d'une clé de 10 chiffres.
        /// </summary>
        /// <param name="cle">La clé de 10 chiffres.</param>
        /// <returns>Un tableau d'octets représentant la clé générée.</returns>
        private static byte[] GenererCle(string cle)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] sha = sha256.ComputeHash(Encoding.UTF8.GetBytes(cle));
                return sha;
            }
        }

        /// <summary>
        /// Chiffre un texte en utilisant la clé spécifiée.
        /// </summary>
        /// <param name="texte">Le texte à chiffrer.</param>
        /// <param name="cle">La clé de chiffrement de 10 chiffres.</param>
        /// <returns>Le texte chiffré.</returns>
        public static string Chiffrer(string texte, string cle)
        {
            string texteChiffre;
            byte[] cleEtendue = GenererCle(cle);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = cleEtendue;
                aesAlg.IV = new byte[16]; // Initial Vector rempli de zéros

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        swEncrypt.Write(texte);
                    }
                    texteChiffre = Convert.ToBase64String(msEncrypt.ToArray());
                }
            }

            return texteChiffre;
        }

        /// <summary>
        /// Déchiffre un texte chiffré en utilisant la clé spécifiée.
        /// </summary>
        /// <param name="texteChiffre">Le texte chiffré à déchiffrer.</param>
        /// <param name="cle">La clé de déchiffrement de 10 chiffres.</param>
        /// <returns>Le texte déchiffré.</returns>
        public static string Dechiffrer(string texteChiffre, string cle)
        {
            byte[] cleEtendue = GenererCle(cle);
            string texteDechiffre;
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = cleEtendue;
                aesAlg.IV = new byte[16]; // Initial Vector rempli de zéros

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(texteChiffre)))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        texteDechiffre = srDecrypt.ReadToEnd();
                    }
                }
            }
            return texteDechiffre;
        }

        /// <summary>
        /// Calcule le hachage SHA-256 d'un texte.
        /// </summary>
        /// <param name="texte">Le texte à hacher.</param>
        /// <returns>Le hachage SHA-256 du texte.</returns>
        public static string HashSHA256(string texte)
        {
            // Convertir le texte en tableau d'octets
            byte[] texteEnBytes = Encoding.UTF8.GetBytes(texte);

            // Calculer le hash
            byte[] hashBytes;
            using (SHA256 sha256 = SHA256.Create())
            {
                hashBytes = sha256.ComputeHash(texteEnBytes);
            }

            // Convertir le hash en chaîne hexadécimale
            string hashHex = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            return hashHex;
        }
    }
}
