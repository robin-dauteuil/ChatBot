using System;
using System.Collections.Generic;
using System.IO;
using Client.Exceptions;
using Client.VueModel;
using Model;

namespace Client.Model
{
    internal class FichierCSVImporteur : FichierImporteur
    {
        // Déclarez les en-têtes obligatoires et optionnels
        private readonly string[] enTetesObligatoires = { "Nom", "Prenom", "Telephone" };
        private readonly string[] enTetesOptionnels = { "Mail", "Adresse", "CodePostal" };

        public FichierCSVImporteur()
        {
            enTetesAttendus = enTetesObligatoires;
            format = "CSV";
        }

        public override List<ProspectVM> ImporterFichier(string chemin, string source)
        {
            List<ProspectVM> listeProspects = new List<ProspectVM>();

            using (var reader = new StreamReader(chemin))
            {
                // Lire la première ligne du fichier (en-tête)
                var enTete = reader.ReadLine();
                var enTetesCols = enTete.Split(',');

                // Vérifier les en-têtes obligatoires
                if (!enTetesObligatoires.All(enTetesCols.Contains))
                {
                    string enTetes = string.Join(", ", enTetesObligatoires);
                    throw new FormatException($"Les en-têtes obligatoires sont manquants. Les en-têtes attendus sont : {enTetes}.");
                }

                // Obtenir l’index des colonnes, y compris celles qui sont optionnelles
                var indexNom = Array.IndexOf(enTetesCols, "Nom");
                var indexPrenom = Array.IndexOf(enTetesCols, "Prenom");
                var indexTelephone = Array.IndexOf(enTetesCols, "Telephone");
                var indexMail = Array.IndexOf(enTetesCols, "Mail");
                var indexAdresse = Array.IndexOf(enTetesCols, "Adresse");
                var indexCodePostal = Array.IndexOf(enTetesCols, "CodePostal");

                // Lire les lignes suivantes (données)
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');

                    // Vérifier que les colonnes obligatoires sont présentes
                    if (values.Length < enTetesObligatoires.Length)
                    {
                        throw new FormatException("Le fichier contient une ligne avec un nombre de colonnes insuffisant.");
                    }

                    // Formatage du numéro de téléphone
                    string numTelNonFormat = values[indexTelephone];
                    string numTelFormat = ConvertirNumeroFormatFrancaisSansEspace(numTelNonFormat);

                    // Créer un objet ProspectVM pour chaque ligne du CSV
                    var prospect = new Prospect(0, values[indexNom], values[indexPrenom], numTelFormat, DateTime.Now, Statut.NON_CONTACTE);
                    ProspectVM prospectVM = new ProspectVM(prospect);

                    // Ajouter la source au prospect
                    if (numTelFormat.Length == 10)
                    {
                        prospectVM.sources.Add(source);

                        // Ajout des champs optionnels, s'ils existent
                        if (indexMail != -1 && !string.IsNullOrWhiteSpace(values[indexMail]))
                        {
                            prospectVM.mail = values[indexMail];
                        }
                        if (indexAdresse != -1 && !string.IsNullOrWhiteSpace(values[indexAdresse]))
                        {
                            prospectVM.adresse = values[indexAdresse];
                        }
                        if (indexCodePostal != -1 && !string.IsNullOrWhiteSpace(values[indexCodePostal]))
                        {
                            prospectVM.codePostal = values[indexCodePostal];
                        }

                        // Ajouter le prospect à la liste
                        listeProspects.Add(prospectVM);
                    }
                    else
                    {
                        throw new ExceptionNumTel($"Le prospect {prospectVM.nom} {prospectVM.prenom} n'a pas été importé car le numéro de téléphone n'est pas valide.");
                    }
                }
            }

            return listeProspects;
        }
    }
}
