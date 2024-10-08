using Model;
using MySqlConnector;
using Serveur.Model;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.Arm;

namespace Serveur.Data
{
    public class ProspectDAO : BDDConnector, IProspectDAOServeur
    {

        public bool ModifierProspect(Prospect prospect)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Prospect> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            MySqlConnection conn = CreateConn();

            try
            {
                conn.Open();

                // Requête SQL pour récupérer tous les prospects
                string query = "SELECT idProspect, nom, prenom, telephone, dateImport, isBlacklisted, idStatus FROM Prospects";

                // Créer la commande SQL
                MySqlCommand cmd = new MySqlCommand(query, conn);

                // Exécuter la commande et lire les résultats
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    // Parcourir les enregistrements
                    while (reader.Read())
                    {
                        // Créer un objet Prospect pour chaque enregistrement
                        Prospect prospect = new Prospect
                        (
                            reader.GetInt32("idProspect"),
                            reader.GetString("nom"),
                            reader.GetString("prenom"),
                            reader.GetString("telephone"),
                            DateTime.Parse(reader.GetString("dateImport")), // Conversion de la date
                            reader.GetBoolean("isBlacklisted"),
                            (Statut)reader.GetInt32("idStatus") // Associer le statut à partir de l'ID
                        );

                        // Ajouter le prospect à la liste
                        prospects.Add(prospect);
                    }
                }

            }
            finally
            {
                
                conn.Close();
            }

            return prospects;
        }
        public bool SupprimerProspect(int id)
        {
            throw new NotImplementedException();
        }

        public bool AjouterProspect(Prospect? prospect)
        {
            throw new NotImplementedException();
        }
    } 
}
