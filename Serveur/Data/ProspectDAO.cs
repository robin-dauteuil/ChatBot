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

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                }
            }

            return prospects.AsEnumerable();
        }



        public bool SupprimerProspect(int prospectId)
        {

            MySqlConnection conn = CreateConn();
            // Requête SQL pour anonymiser le prospect (ne conserver que le numéro de téléphone)
            string requeteUpdateProspect = @"UPDATE Prospects 
                                            SET nom = NULL, 
                                            prenom = NULL, 
                                            dateImport = NULL, 
                                            isBlacklisted = @isBlacklisted,
                                            idStatus = NULL

                                            WHERE idProspect = @idProspect";


            // Requête SQL pour récupérer l'ID de la source liée à ce prospect
            string requeteRecupererSource = "SELECT idSource FROM Provenir WHERE idProspect = @idProspect";

            // Requête SQL pour supprimer l'association entre le prospect et la source
            string requeteSupprimerAssociation = "DELETE FROM Provenir WHERE idProspect = @idProspect";

            // Requête SQL pour vérifier s'il reste des prospects associés à la source
            string requeteVerifierAutresProspects = "SELECT COUNT(*) FROM Provenir WHERE idSource = @idSource";

            // Requête SQL pour supprimer la source de la table `Sources`
            string requeteSupprimerSource = "DELETE FROM Sources WHERE idSource = @idSource";

            using (conn)
            {
                try
                {
                    conn.Open();
                    int idSource = -1;

                    // Récupérer l'ID de la source associée à ce prospect
                    using (MySqlCommand commandRecupererSource = new MySqlCommand(requeteRecupererSource, conn))
                    {
                        commandRecupererSource.Parameters.AddWithValue("@idProspect", prospectId);

                        using (var reader = commandRecupererSource.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                idSource = Convert.ToInt32(reader["idSource"]);
                            }
                        }
                    }

                    

                    // Anonymiser le prospect (ne conserver que le numéro de téléphone)
                    using (MySqlCommand commandUpdateProspect = new MySqlCommand(requeteUpdateProspect, conn))
                    {
                        commandUpdateProspect.Parameters.AddWithValue("@isBlacklisted", true);    // Marquer le prospect comme blacklisté
                        commandUpdateProspect.Parameters.AddWithValue("@idProspect", prospectId); // ID du prospect à anonymiser
                        commandUpdateProspect.ExecuteNonQuery();
                    }

                    // Supprimer l'association entre le prospect et la source dans `Provenir`
                    using (MySqlCommand commandSupprimerAssociation = new MySqlCommand(requeteSupprimerAssociation, conn))
                    {
                        commandSupprimerAssociation.Parameters.AddWithValue("@idProspect", prospectId);
                        commandSupprimerAssociation.ExecuteNonQuery();
                    }

                    // Vérifier s'il reste d'autres prospects associés à cette source
                    using (MySqlCommand commandVerifierAutresProspects = new MySqlCommand(requeteVerifierAutresProspects, conn))
                    {
                        commandVerifierAutresProspects.Parameters.AddWithValue("@idSource", idSource);
                        int count = Convert.ToInt32(commandVerifierAutresProspects.ExecuteScalar());

                        if (count == 0) // S'il ne reste aucun autre prospect pour cette source
                        {
                            // Supprimer la source de la table `Sources`
                            using (MySqlCommand commandSupprimerSource = new MySqlCommand(requeteSupprimerSource, conn))
                            {
                                commandSupprimerSource.Parameters.AddWithValue("@idSource", idSource);
                                int rowsAffected = commandSupprimerSource.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    Console.WriteLine($"La source avec ID {idSource} a été supprimée car le prospect était le dernier associé.");
                                }
                            }
                        }
                    }

                    Console.WriteLine($"Le prospect avec ID {prospectId} a été anonymisé et l'association avec la source supprimée.");
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de la mise à jour du prospect avec ID {prospectId}: {ex.Message}");
                    
                }

                return true;
            }
        }


        public bool AjouterProspect(Prospect? prospect)
        {
            throw new NotImplementedException();
        }
    } 
}
