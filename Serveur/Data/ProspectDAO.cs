using Microsoft.Extensions.Logging;
using Model;
using MySqlConnector;
using Serveur.Model;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.Arm;

namespace Serveur.Data
{
    public class ProspectDAO : BDDConnector, IProspectDAOServeur
    {

        /*public async Task<bool> ModifierProspect(Prospect prospect)
        {
            Prospect prospectAModifier = prospect;

            MySqlConnection conn = CreateConn();
            try
            {
                await conn.OpenAsync();
                
                string requete = "UPDATE Prospects SET nom = @nom, prenom = @prenom, telephone = @telephone WHERE idProspect = @idProspect";
                
                MySqlCommand cmd = new MySqlCommand(requete, conn);

                cmd.Parameters.AddWithValue("@nom", prospect.nom);
                cmd.Parameters.AddWithValue("@prenom", prospect.prenom);
                cmd.Parameters.AddWithValue("@telephone", prospect.telephone);
                //cmd.Parameters.AddWithValue("@idStatus", prospect.statut);
                //A voir pour sources
                cmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);

                bool res = await cmd.ExecuteNonQueryAsync() > 0; //si = 1 alors true, sinon false
                
                return res;
            }
            catch (MySqlException ex)
            {
                return false;
            }
            finally
            {
                conn.Close();
            }

        }*/

        public async Task<bool> ModifierProspect(Prospect prospect)
        {
            Prospect prospectAModifier = prospect;

            MySqlConnection conn = CreateConn();
            try
            {
                await conn.OpenAsync();

                string requete = "UPDATE Prospects SET nom = @nom, prenom = @prenom, telephone = @telephone WHERE idProspect = @idProspect";

                MySqlCommand cmd = new MySqlCommand(requete, conn);

                cmd.Parameters.AddWithValue("@nom", prospect.nom);
                cmd.Parameters.AddWithValue("@prenom", prospect.prenom);
                cmd.Parameters.AddWithValue("@telephone", prospect.telephone);
                //cmd.Parameters.AddWithValue("@idStatus", prospect.statut);
                //A voir pour sources
                cmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);

                bool resProspect = await cmd.ExecuteNonQueryAsync() > 0; //si = 1 alors true, sinon false



                string deleteQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";
                MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, conn);
                deleteCmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);
                bool resSuppressionLienSources = await deleteCmd.ExecuteNonQueryAsync() > 0;
                bool resCreationLienSources = false;


                // Ajouter les nouvelles associations de sources
                foreach (string sourceNom in prospect.sources)
                {
                    // Vérifier si la source existe déjà
                    int idSource;
                    string selectQuery = "SELECT idSource FROM sources WHERE Nom = @sourceNom";
                    MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn);
                    selectCmd.Parameters.AddWithValue("@sourceNom", sourceNom);
                    object result = await selectCmd.ExecuteScalarAsync();

                    if (result != null)
                    {
                        // La source existe déjà, récupérer son ID
                        idSource = Convert.ToInt32(result);
                    }
                    else
                    {
                        // La source n'existe pas, on l'ajoute à la table sources
                        string insertSourceQuery = "INSERT INTO sources (Nom) VALUES (@sourceNom)";
                        MySqlCommand insertSourceCmd = new MySqlCommand(insertSourceQuery, conn);
                        insertSourceCmd.Parameters.AddWithValue("@sourceNom", sourceNom);
                        await insertSourceCmd.ExecuteNonQueryAsync();

                        // Récupérer l'ID de la nouvelle source
                        idSource = (int)insertSourceCmd.LastInsertedId;
                    }

                    // Insérer l'association dans la table provenir
                    string insertProvenirQuery = "INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource)";
                    MySqlCommand insertProvenirCmd = new MySqlCommand(insertProvenirQuery, conn);
                    insertProvenirCmd.Parameters.AddWithValue("@idProspect", prospect.idProspect);
                    insertProvenirCmd.Parameters.AddWithValue("@idSource", idSource);
                    await insertProvenirCmd.ExecuteNonQueryAsync();
                }



                return resProspect && resSuppressionLienSources && resCreationLienSources;
            }
            catch (MySqlException ex)
            {
                return false;
            }
            finally
            {
                conn.Close();
            }

        }
        public async Task<List<string>> RecupererSourcesDeProspect(int id)
        {
            List<string> sources = new List<string>();

            using (MySqlConnection conn = CreateConn())
            {
                try
                {
                    await conn.OpenAsync();

                    string requete = @"
                        SELECT s.Nom 
                        FROM sources s
                        JOIN provenir p ON s.idSource = p.idSource
                        JOIN prospects pr ON p.idProspect = pr.idProspect
                        WHERE pr.idProspect = @idProspect;
                    ";

                    using (MySqlCommand cmd = new MySqlCommand(requete, conn))
                    {
                        cmd.Parameters.AddWithValue("@idProspect", id);

                        using (MySqlDataReader reader = await cmd.ExecuteReaderAsync()) 
                        {
                            while (await reader.ReadAsync())
                            {
                                sources.Add(reader.GetString("Nom"));
                            }
                        }
                    }
                }
                catch (MySqlException ex)
                {

                }
            }

            return sources;
        }

        public IEnumerable<Prospect> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            MySqlConnection conn = CreateConn();

            try
            {
                conn.OpenAsync();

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
