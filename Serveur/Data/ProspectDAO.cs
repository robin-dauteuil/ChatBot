using Model;
using MySqlConnector;
using Serveur.Model;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;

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
            MySqlConnection conn = CreateConn();

            bool result = false;

            using (conn)
            {
                // Ouvrir la connexion
                conn.Open();


                try
                {
                    List<int> idSources = new List<int>();
                    // 1. Insérer la source si elle n'existe pas encore
                    foreach(string source in prospect.sources)
                    {
                        idSources.Add(InsererSourceSiInexistante(conn, source));

                    }
                    

                    // 2. Insérer le prospect dans la table `Prospects` seulement s'il n'existe pas (basé sur le téléphone)
                    string insertProspectQuery = @"INSERT IGNORE INTO Prospects (nom, prenom, telephone, dateImport, isBlacklisted, idStatus) 
                                                           VALUES (@nom, @prenom, @telephone, @dateImport, @estBloque, @idStatus);";

                    using (var command = new MySqlCommand(insertProspectQuery, conn))
                    {
                        // Ajouter les paramètres à la commande SQL
                        command.Parameters.AddWithValue("@nom", prospect.nom);
                        command.Parameters.AddWithValue("@prenom", prospect.prenom);
                        command.Parameters.AddWithValue("@telephone", prospect.telephone);
                        command.Parameters.AddWithValue("@dateImport", prospect.dateImport);
                        command.Parameters.AddWithValue("@estBloque", prospect.estBloque);
                        command.Parameters.AddWithValue("@idStatus", prospect.statut);

                        // Exécuter l'insertion. Si le prospect existe déjà (numéro unique), cette commande sera ignorée.
                        command.ExecuteNonQuery();
                    }

                    // 3. Récupérer l'ID du prospect s'il a été inséré (ou qu'il existait déjà)
                    int idProspect = RecupererIdProspect(conn, prospect.telephone);
                    if (idProspect > 0)
                    {
                        // 4. Associer le prospect à la source dans la table `Provenir`
                        string insertProvenirQuery = @"INSERT IGNORE INTO Provenir (idProspect, idSource) 
                                                               VALUES (@idProspect, @idSource)";


                        foreach(int idSource in idSources)
                        {
                            using (var commandProvenir = new MySqlCommand(insertProvenirQuery, conn))
                            {
                                commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                                commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                                // Exécuter la commande d'insertion dans Provenir
                                commandProvenir.ExecuteNonQuery();
                            }

                        }
                        
                    }

                    result = true;
                }
                finally
                {
                    conn.Close();
                }

                return result;
            }
        }
    



        /// <summary>
        /// Insère la source dans la table `Sources` si elle n'existe pas, et retourne son ID.
        /// Utilise `INSERT IGNORE` pour éviter d'insérer des doublons.
        /// </summary>
        /// <param name="conn">Connexion à la base de données</param>
        /// <param name="transaction">Transaction en cours</param>
        /// <param name="nomSource">Nom de la source à insérer</param>
        /// <returns>ID de la source existante ou nouvellement créée</returns>
        private int InsererSourceSiInexistante(MySqlConnection conn,string nomSource)
        {
            // Insérer la source si elle n'existe pas encore avec `INSERT IGNORE`
            string insertSourceQuery = @"INSERT IGNORE INTO Sources (Nom) VALUES (@Nom);";

            using (var commandInsert = new MySqlCommand(insertSourceQuery, conn))
            {
                commandInsert.Parameters.AddWithValue("@Nom", nomSource);
                commandInsert.ExecuteNonQuery(); // Exécuter l'insertion (ou l'ignorer si doublon)
            }

            // Récupérer l'ID de la source, que l'insertion ait eu lieu ou non
            string selectSourceQuery = @"SELECT idSource FROM Sources WHERE Nom = @Nom LIMIT 1";

            using (var commandSelect = new MySqlCommand(selectSourceQuery, conn))
            {
                commandSelect.Parameters.AddWithValue("@Nom", nomSource);
                return Convert.ToInt32(commandSelect.ExecuteScalar()); // Retourner l'ID de la source
            }
        }



        public bool ImporterProspects(List<Prospect> prospects)
        {
            MySqlConnection conn = CreateConn();

            bool result = false;

            using (conn)
            {
                // Ouvrir la connexion
                conn.Open();

                
                    try
                    {

                        foreach (var prospect in prospects)
                        {
                            // 1. Insérer la source si elle n'existe pas encore
                            int idSource = InsererSourceSiInexistante(conn, prospect.sources[0]);

                            // 2. Insérer le prospect dans la table `Prospects` seulement s'il n'existe pas (basé sur le téléphone)
                            string insertProspectQuery = @"INSERT IGNORE INTO Prospects (nom, prenom, telephone, dateImport, isBlacklisted, idStatus) 
                                                   VALUES (@nom, @prenom, @telephone, @dateImport, @estBloque, @idStatus);";

                            using (var command = new MySqlCommand(insertProspectQuery, conn))
                            {
                                // Ajouter les paramètres à la commande SQL
                                command.Parameters.AddWithValue("@nom", prospect.nom);
                                command.Parameters.AddWithValue("@prenom", prospect.prenom);
                                command.Parameters.AddWithValue("@telephone", prospect.telephone);
                                command.Parameters.AddWithValue("@dateImport", prospect.dateImport);
                                command.Parameters.AddWithValue("@estBloque", prospect.estBloque);
                                command.Parameters.AddWithValue("@idStatus", prospect.statut);

                                // Exécuter l'insertion. Si le prospect existe déjà (numéro unique), cette commande sera ignorée.
                                command.ExecuteNonQuery();
                            }

                            // 3. Récupérer l'ID du prospect s'il a été inséré (ou qu'il existait déjà)
                            int idProspect = RecupererIdProspect(conn, prospect.telephone);
                            if (idProspect > 0)
                            {
                                // 4. Associer le prospect à la source dans la table `Provenir`
                                string insertProvenirQuery = @"INSERT IGNORE INTO Provenir (idProspect, idSource) 
                                                       VALUES (@idProspect, @idSource)";

                                using (var commandProvenir = new MySqlCommand(insertProvenirQuery, conn))
                                {
                                    commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                                    commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                                    // Exécuter la commande d'insertion dans Provenir
                                    commandProvenir.ExecuteNonQuery();
                                }
                            }
                        }

                        result = true;

                        Console.WriteLine("Tous les prospects ont été insérés avec succès dans la base de données.");
                    }
                    catch (Exception ex)
                    {
                        // Rollback de la transaction en cas d'erreur
                        Console.WriteLine($"Erreur lors de l'insertion des prospects : {ex.Message}");
                        
                    }
                

                // Fermer la connexion
                conn.Close();
            }

            return result;
        }

        /// <summary>
        /// Récupère l'ID du prospect basé sur le numéro de téléphone.
        /// </summary>
        private int RecupererIdProspect(MySqlConnection conn, string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM Prospects WHERE telephone = @telephone LIMIT 1";

            using (var commandSelect = new MySqlCommand(selectQuery, conn))
            {
                commandSelect.Parameters.AddWithValue("@telephone", telephone);
                var result = commandSelect.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    } 
}
