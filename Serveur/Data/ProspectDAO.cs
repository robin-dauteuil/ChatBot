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

        /// <summary>
        /// Permet de récupérer tous les prospects de la BDD
        /// </summary>
        /// <returns>Liste de tous les prospects</returns>
        public IEnumerable<Prospect> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            MySqlConnection conn = CreateConn();
            MySqlConnection conn2 = CreateConn();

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
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            DateTime.Parse(reader.GetString(4)), // Conversion de la date
                            reader.GetBoolean(5),
                            (Statut)Enum.Parse(typeof(Statut), reader.GetInt32(6).ToString()) // Associer le statut à partir de l'ID
                        );

                        // Ajouter le prospect à la liste
                        prospects.Add(prospect);
                    }
                }

                conn2.Open();

                foreach (Prospect prospect in prospects)
                {
                    string query2 = "SELECT S.Nom " +
                        "FROM Sources S " +
                        "INNER JOIN Provenir P ON S.idSource = P.idSource " +
                        "WHERE P.idProspect = @idProspect;";

                    // Créer la commande SQL
                    MySqlCommand cmd2 = new MySqlCommand(query2, conn2);

                    // Ajouter le paramètre
                    cmd2.Parameters.AddWithValue("@idProspect", prospect.idProspect);

                    // Exécuter la commande et lire les résultats
                    using (MySqlDataReader reader = cmd2.ExecuteReader())
                    {
                        // Parcourir les enregistrements
                        while (reader.Read())
                        {
                            prospect.sources.Add(reader.GetString(0));
                        }
                    }
                }
            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                    conn2.Close();
                }
            }

            return prospects.AsEnumerable();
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
