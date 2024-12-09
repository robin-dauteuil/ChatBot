using System;
using System.Collections.Generic;
using System.IO;
using Client.Exceptions;
using Client.Model.Prospectss;
using Client.VueModel.Prospectss;

namespace Client.Model.ImportFichier
{
    /// <summary>
    /// Classe responsable de l'importation des fichiers au format CSV contenant des prospects.
    /// </summary>
    public class FichierCSVImporteur : FichierImporteur
    {
        // Déclarez les en-têtes obligatoires et optionnels
        private readonly string[] enTetesObligatoires = { "Nom", "Prenom", "Telephone" };
        private readonly string[] enTetesOptionnels = { "Mail", "Adresse", "CodePostal" };


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="FichierCSVImporteur"/>.
        /// Configure les en-têtes obligatoires attendus et le format du fichier comme étant "CSV".
        /// </summary>
        public FichierCSVImporteur()
        {
            enTetesAttendus = enTetesObligatoires;
            format = "CSV";
        }




        /// <summary>
        /// Importe un fichier CSV de prospects et retourne une liste de prospects convertis en objets <see cref="ProspectVM"/>.
        /// </summary>
        /// <param name="chemin">Le chemin du fichier CSV à importer.</param>
        /// <param name="source">La source associée aux prospects importés.</param>
        /// <returns>Une liste d'objets <see cref="ProspectVM"/> représentant les prospects importés.</returns>
        /// <exception cref="FormatException">
        /// Lancée si les en-têtes obligatoires sont manquants ou si une ligne ne contient pas le nombre minimal de colonnes requises.
        /// </exception>
        /// <exception cref="ExceptionNumTel">
        /// Lancée si le numéro de téléphone du prospect n'est pas valide (c'est-à-dire qu'il ne respecte pas le format français standard de 10 chiffres).
        /// </exception>
        /// <exception cref="IOException">
        /// Lancée si le fichier ne peut pas être lu (par exemple, en cas de permissions insuffisantes ou de fichier introuvable).
        /// </exception>
        public override List<ProspectVM> ImporterFichier(string chemin, string source)
        {
            List<ProspectVM> listeProspects = new List<ProspectVM>();

            using (var reader = new StreamReader(chemin))
            {
                // Étape 1 : Lecture et validation des en-têtes
                var enTetesCols = LireEtVerifierEntetes(reader);

                // Étape 2 : Obtenir les index des colonnes
                var indexColonnes = ObtenirIndexColonnes(enTetesCols);

                // Étape 3 : Parcourir les lignes de données
                while (!reader.EndOfStream)
                {
                    var ligne = reader.ReadLine();
                    ProspectVM prospectVM = TraiterLigne(ligne, indexColonnes, source);
                    listeProspects.Add(prospectVM);
                }
            }

            return listeProspects;
        }

        
        private string[] LireEtVerifierEntetes(StreamReader reader)
        {
            var enTete = reader.ReadLine();
            var enTetesCols = enTete.Split(',');

            if (!enTetesObligatoires.All(enTetesCols.Contains))
            {
                string enTetes = string.Join(", ", enTetesObligatoires);
                throw new FormatException($"Les en-têtes obligatoires sont manquants. Les en-têtes attendus sont : {enTetes}.");
            }

            return enTetesCols;
        }

       
        private Dictionary<string, int> ObtenirIndexColonnes(string[] enTetesCols)
        {
            Dictionary<string, int> dicoIndex = new Dictionary<string, int>
            {
            { "Nom", Array.IndexOf(enTetesCols, "Nom") },
            { "Prenom", Array.IndexOf(enTetesCols, "Prenom") },
            { "Telephone", Array.IndexOf(enTetesCols, "Telephone") },
            { "Mail", Array.IndexOf(enTetesCols, "Mail") },
            { "Adresse", Array.IndexOf(enTetesCols, "Adresse") },
            { "CodePostal", Array.IndexOf(enTetesCols, "CodePostal") }
            };

            return dicoIndex;
        }

       
        private ProspectVM TraiterLigne(string ligne, Dictionary<string, int> indexColonnes, string source)
        {
            var values = ligne.Split(',');

            // Vérifier que toutes les colonnes obligatoires sont présentes
            if (values.Length < enTetesObligatoires.Length)
            {
                throw new FormatException("Le fichier contient une ligne avec un nombre de colonnes insuffisant.");
            }

            // Formatage du numéro de téléphone
            string numTelNonFormat = values[indexColonnes["Telephone"]];
            string numTelFormat = ConvertirNumeroFormatFrancaisSansEspace(numTelNonFormat);

            // Créer un objet Prospect
            var prospect = new Prospect(0, values[indexColonnes["Nom"]], values[indexColonnes["Prenom"]], numTelFormat, DateTime.Now);

            // Créer un objet ProspectVM
            ProspectVM prospectVM = new ProspectVM(prospect)
            {
                sources = { source }
            };

            // Ajout des champs optionnels, s'ils existent
            AjouterChampsOptionnels(prospectVM, values, indexColonnes);

            return prospectVM;
        }

        
        private void AjouterChampsOptionnels(ProspectVM prospectVM, string[] values, Dictionary<string, int> indexColonnes)
        {
            if (indexColonnes["Mail"] != -1 && !string.IsNullOrWhiteSpace(values[indexColonnes["Mail"]]))
            {
                prospectVM.mail = values[indexColonnes["Mail"]];
            }
            if (indexColonnes["Adresse"] != -1 && !string.IsNullOrWhiteSpace(values[indexColonnes["Adresse"]]))
            {
                prospectVM.adresse = values[indexColonnes["Adresse"]];
            }
            if (indexColonnes["CodePostal"] != -1 && !string.IsNullOrWhiteSpace(values[indexColonnes["CodePostal"]]))
            {
                prospectVM.codePostal = values[indexColonnes["CodePostal"]];
            }
        }

    }
}
