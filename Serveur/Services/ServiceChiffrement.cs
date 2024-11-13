using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.Services
{
    public class ServiceChiffrement
    {
        /// <summary>
        /// Fonction de chiffrement AES
        /// </summary>
        /// <param name="texteClair"></param>
        /// <param name="cle"></param>
        /// <returns></returns>
        public static string Chiffrer(string texteClair, string cle)
        {
            // Convertir la clé en tableau d'octets
            byte[] cleBytes = Encoding.UTF8.GetBytes(cle);

            // Créer une instance de Aes
            using (Aes aes = Aes.Create())
            {
                // Définir la clé et générer un vecteur d'initialisation aléatoire
                aes.Key = cleBytes;
                aes.GenerateIV();

                // Créer un chiffreur pour effectuer la transformation
                ICryptoTransform chiffreur = aes.CreateEncryptor(aes.Key, aes.IV);

                // Créer les flux utilisés pour le chiffrement.
                using (MemoryStream ms = new MemoryStream())
                {
                    // Ecrire le vecteur d'initialisation au début du flux
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    using (CryptoStream cs = new CryptoStream(ms, chiffreur, CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            // Ecrire toutes les données dans le flux.
                            sw.Write(texteClair);
                        }
                        byte[] bytesChiffres = ms.ToArray();
                        return Convert.ToBase64String(bytesChiffres);
                    }
                }
            }
        }

        /// <summary>
        /// Fonction de déchiffrement AES
        /// </summary>
        /// <param name="texteChiffre"></param>
        /// <param name="cle"></param>
        /// <returns></returns>
        public static string Dechiffrer(string texteChiffre, string cle)
        {
            // Convertir la clé et le texte chiffré en tableaux d'octets
            byte[] cleBytes = Encoding.UTF8.GetBytes(cle);
            byte[] bytesChiffres = Convert.FromBase64String(texteChiffre);

            // Extraire le vecteur d'initialisation du début du texte chiffré
            byte[] iv = new byte[16];
            Array.Copy(bytesChiffres, 0, iv, 0, iv.Length);

            // Créer une instance de Aes
            using (Aes aes = Aes.Create())
            {
                // Définir la clé et le vecteur d'initialisation
                aes.Key = cleBytes;
                aes.IV = iv;

                // Créer un déchiffreur pour effectuer la transformation
                ICryptoTransform dechiffreur = aes.CreateDecryptor(aes.Key, aes.IV);

                // Créer les flux utilisés pour le déchiffrement.
                using (MemoryStream ms = new MemoryStream(bytesChiffres, iv.Length, bytesChiffres.Length - iv.Length))
                {
                    using (CryptoStream cs = new CryptoStream(ms, dechiffreur, CryptoStreamMode.Read))
                    {
                        using (StreamReader sr = new StreamReader(cs))
                        {
                            // Lire les données déchiffrées du flux.
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Fonction de hachage SHA-256
        /// </summary>
        /// <param name="texte"></param>
        /// <returns></returns>
        public static string HashSHA256(string texte)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texte));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}
