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

        private MySqlConnection _connection;

        public ProspectDAO()
        {
            this._connection = CreateConn();
        }


        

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
                _connection.Open();

                // Requête SQL pour récupérer tous les prospects
                string query = "SELECT idProspect, nom, prenom, telephone, dateImport, isBlacklisted, idStatus FROM Prospects";

                // Créer la commande SQL
                MySqlCommand cmd = new MySqlCommand(query, _connection);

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


        /// <summary>
        /// Méthode pour ajouter un prospect individuellement. Elle gère l'ouverture/fermeture de la connexion si nécessaire.
        /// </summary>
        public async Task<bool> AjouterProspect(Prospect prospect)
        {

            //MySqlConnection conn = CreateConn();
            bool result = false;

            // Variable pour suivre si la connexion a été ouverte localement
            bool openedLocally = false;

            try
            {
                // Vérifier si la connexion est déjà ouverte ; sinon, l'ouvrir localement
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                    openedLocally = true;
                }

                List<int> idSources = new List<int>();

                // 1. Insérer la source si elle n'existe pas encore
                foreach (string source in prospect.sources)
                {
                    idSources.Add(InsererSourceSiInexistante(_connection, source));
                }

                // 2. Insérer le prospect dans la table `Prospects` seulement s'il n'existe pas (basé sur le téléphone)
                string insertProspectQuery = @"INSERT IGNORE INTO Prospects (nom, prenom, telephone, dateImport, isBlacklisted, idStatus) 
                                           VALUES (@nom, @prenom, @telephone, @dateImport, @estBloque, @idStatus);";

                using (var command = new MySqlCommand(insertProspectQuery, _connection))
                {
                    // Ajouter les paramètres à la commande SQL
                    command.Parameters.AddWithValue("@nom", prospect.nom);
                    command.Parameters.AddWithValue("@prenom", prospect.prenom);
                    command.Parameters.AddWithValue("@telephone", prospect.telephone);
                    command.Parameters.AddWithValue("@dateImport", prospect.dateImport);
                    command.Parameters.AddWithValue("@estBloque", prospect.estBloque);
                    command.Parameters.AddWithValue("@idStatus", prospect.statut);

                    // Exécuter l'insertion. Si le prospect existe déjà (numéro unique), cette commande sera ignorée.
                    command.ExecuteNonQueryAsync();
                }

                // 3. Récupérer l'ID du prospect s'il a été inséré (ou qu'il existait déjà)
                int idProspect = RecupererIdProspect(_connection, prospect.telephone);
                if (idProspect > 0)
                {
                    // 4. Associer le prospect à la source dans la table `Provenir`
                    string insertProvenirQuery = @"INSERT IGNORE INTO Provenir (idProspect, idSource) 
                                               VALUES (@idProspect, @idSource)";

                    foreach (int idSource in idSources)
                    {

                        using (var commandProvenir = new MySqlCommand(insertProvenirQuery, _connection))
                        {
                            commandProvenir.Parameters.AddWithValue("@idProspect", idProspect);
                            commandProvenir.Parameters.AddWithValue("@idSource", idSource);

                            // Exécuter la commande d'insertion dans Provenir
                            commandProvenir.ExecuteNonQueryAsync();
                        }
                    }
                }

                result = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout du prospect : {ex.Message}");
            }
            finally
            {
                // Fermer la connexion seulement si elle a été ouverte localement
                if (openedLocally && _connection.State == System.Data.ConnectionState.Open)
                {
                    _connection.Close();
                }
            }

            return result;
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




        /// <summary>
        /// Méthode principale pour importer plusieurs prospects avec une seule ouverture de connexion.
        /// </summary>
        public async Task<bool> ImporterProspects(List<Prospect> prospects)
        {
            bool result = false;

            try
            {
                // Ouvrir la connexion une fois pour l'importation globale
                if (_connection.State != System.Data.ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                foreach (var prospect in prospects)
                {
                    AjouterProspect(prospect);  // Appeler `AjouterProspect` avec la même connexion
                }

                result = true;
                Console.WriteLine("Tous les prospects ont été insérés avec succès dans la base de données.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'insertion des prospects : {ex.Message}");
            }
            finally
            {
                // Fermer la connexion après toutes les opérations, si elle a été ouverte par cette méthode
                if (_connection.State == System.Data.ConnectionState.Open)
                {
                    _connection.Close();
                }
            }

            return result;
        }

        /// <summary>
        /// Récupère l'ID du prospect basé sur le numéro de téléphone.
        /// </summary>
        private int RecupererIdProspect(MySqlConnection conn, string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM Prospects WHERE telephone = @telephone LIMIT 1";

            using (var commandSelect = new MySqlCommand(selectQuery, _connection))
            {
                commandSelect.Parameters.AddWithValue("@telephone", telephone);
                var result = commandSelect.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    } 
}
