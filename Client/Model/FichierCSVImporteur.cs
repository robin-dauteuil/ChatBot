using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.IO;
using Client.VueModel;
using System.Windows;
using Client.Exceptions;

namespace Client.Model
{
    internal class FichierCSVImporteur : FichierImporteur//,IFichierImporteur 
    {
        public FichierCSVImporteur()
        {
            enTetesAttendus = new string[] { "Nom", "Prenom", "Telephone" };
            format = "CSV";

        }


        public override List<ProspectVM> ImporterFichier(string chemin, string source)
        {
            List<ProspectVM> listeProspects = new List<ProspectVM>();



            using (var reader = new StreamReader(chemin))
            {
                // Lire la première ligne du fichier (en-tête)
                var enTete = reader.ReadLine();

                // Vérifier les en-têtes
                if (!EstEnTeteValide(enTete))
                {
                    string enTetes = string.Join(", ", enTetesAttendus);
                    throw new FormatException($"Les en-têtes du fichier {format} ne sont pas valides. Les en-têtes attendus sont : {enTetes}.");
                }

                // Lire les lignes suivantes (données)
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');

                    // Vérifier que toutes les colonnes requises sont présentes
                    if (values.Length < enTetesAttendus.Length)
                    {
                        throw new FormatException("Le fichier contient une ligne avec un nombre de colonnes insuffisant.");
                    }

                    //3eme valeur dans la ligne est le numéro de téléphone
                    string numTelNonFormat = values[2];

                    string numTelFormat = ConvertirNumeroFormatFrancaisSansEspace(numTelNonFormat);

                    // Créer un objet ProspectVM pour chaque ligne du CSV
                    ProspectVM prospectVM = new ProspectVM(new Prospect(0, values[0], values[1], numTelFormat, DateTime.Now, Statut.NON_CONTACTE));
                    if (numTelFormat.Length == 10)
                    {
                        prospectVM.sources.Add(source);

                        // Ajouter le prospect à la liste
                        listeProspects.Add(prospectVM);
                    }
                    else
                    {
                        throw new ExceptionNumTel("Le prospect " + prospectVM.nom + " " + prospectVM.prenom + " n'a pas été importé car le numéro de téléphone n'est pas valide.");
                        
                    }
                }
            }

            return listeProspects;
        }

    }

}
