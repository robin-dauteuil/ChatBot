using Microsoft.Extensions.Logging;
using MySqlConnector;
//using Microsoft.Data.Sqlite;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;
using System.Data;
using Serveur.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Serveur.Model.Prospects;
using Serveur.Data.ConnexionBDD;
using Serveur.Services;
using System.Text;

namespace Serveur.Data
{
    /// <summary>
    /// Classe DAO pour la gestion des prospects dans la base de données
    /// Gère l'ajout, la modification et la récupération des prospects.
    /// </summary>
    public class ProspectDAO : IProspectDAOServeur
    {
        private IBDDConnector _connector;
        private ISourceDAO _sourceDAO;
        private string sel2;

        /// <summary>
        /// Constructeur de la classe ProspectDAO.
        /// </summary>
        /// <param name="connector">connecteur à la bdd pour initialiser des DbCommand</param>
        /// <param name="sourceDAO">dao pour faire les opérations sur les sources</param>
        public ProspectDAO(IBDDConnector connector, ISourceDAO sourceDAO)
        {

            _connector = connector;
            _sourceDAO = sourceDAO;
            sel2 = "scelle2";
        }


        /// <summary>
        /// Met à jour le statut d'un prospect dans la base de données.
        /// </summary>
        /// <param name="prospect">L'objet Prospect contenant l'ID et le nouveau statut.</param>
        public async Task MettreAJourStatutProspect(Prospect prospect)
        {

            string query = @"
            UPDATE Prospects
            SET idStatus = @nouveauStatut
            WHERE idProspect = @idProspect;";

            try
            {
                if (_connector.Connection.State != System.Data.ConnectionState.Open)
                    await _connector.Connection.OpenAsync();

                // Créer et configurer la commande
                using (var command = await _connector.CreateCommandAsync(query,
                    ("@idProspect", prospect.idProspect),
                    ("@nouveauStatut", (int)prospect.statut)))
                {
                    // Exécuter la commande
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour du statut du prospect : {ex.Message}");
                throw;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }
        }

        /// <summary>
        /// Modifie un prospect existant dans la base de données.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>True si la modification a réussi, False sinon.</returns>
        public async Task<ApiReponse> ModifierProspect(Prospect prospect)
        {
            ApiReponse apiReponse = new ApiReponse();
            try
            {
                await _connector.Connection.OpenAsync();

                // Mettre à jour les informations du prospect
                string updateQuery = @"
            UPDATE prospects 
            SET nom = @nom, prenom = @prenom, telephone = @telephone, 
                adresse = @adresse, codePostal = @codePostal, mail = @mail 
            WHERE idProspect = @idProspect";

                using (var updateCommand = await _connector.CreateCommandAsync(
                    updateQuery,
                    ("@nom", prospect.nom ?? (object)DBNull.Value),
                    ("@prenom", prospect.prenom ?? (object)DBNull.Value),
                    ("@telephone", prospect.telephone ?? (object)DBNull.Value),
                    ("@adresse", prospect.adresse ?? (object)DBNull.Value),
                    ("@codePostal", prospect.codePostal ?? (object)DBNull.Value),
                    ("@mail", prospect.mail ?? (object)DBNull.Value),
                    ("@idProspect", prospect.idProspect)))
                {
                    bool resProspect = await updateCommand.ExecuteNonQueryAsync() > 0;

                    if (!resProspect)
                    {
                        apiReponse.Success = 1;
                        apiReponse.Message = Ressources.StringsServeur.erreurModifProspect;
                        return apiReponse;
                    }
                }

                // Stocker les anciennes sources
                List<string> anciennesSources = await _sourceDAO.RecupererSourcesDeProspect(prospect.idProspect);

                if (_connector.Connection.State != ConnectionState.Open) // RecupererSourcesDeProspect ferme à la fin la connexion
                    await _connector.Connection.OpenAsync();


                // Supprimer les anciennes associations de sources
                string deleteQuery = "DELETE FROM provenir WHERE idProspect = @idProspect";

                using (var deleteCommand = await _connector.CreateCommandAsync(deleteQuery, ("@idProspect", prospect.idProspect)))
                {
                    await deleteCommand.ExecuteNonQueryAsync();
                }

                // Ajouter les nouvelles associations de sources
                foreach (string sourceNom in prospect.sources)
                {
                    int idSource;

                    // Vérifier si la source existe déjà
                    string selectQuery = "SELECT idSource FROM sources WHERE Nom = @sourceNom";
                    using (var selectCommand = await _connector.CreateCommandAsync(selectQuery, ("@sourceNom", sourceNom)))
                    {
                        object result = await selectCommand.ExecuteScalarAsync();

                        if (result != null)
                        {
                            // La source existe déjà, récupérer son ID
                            idSource = Convert.ToInt32(result);
                        }
                        else
                        {
                            // La source n'existe pas, on l'ajoute à la table sources
                            string insertSourceQuery = "INSERT INTO sources (Nom) VALUES (@sourceNom)";
                            using (var insertSourceCommand = await _connector.CreateCommandAsync(insertSourceQuery, ("@sourceNom", sourceNom)))
                            {
                                await insertSourceCommand.ExecuteNonQueryAsync();
                            }

                            // Récupérer l'ID de la nouvelle source
                            string getLastIdQuery = "SELECT last_insert_rowid()";
                            using (var getLastIdCommand = await _connector.CreateCommandAsync(getLastIdQuery))
                            {
                                idSource = (int)(long)await getLastIdCommand.ExecuteScalarAsync();
                            }
                        }
                    }

                    // Insérer l'association dans la table provenir
                    string insertProvenirQuery = "INSERT INTO provenir (idProspect, idSource) VALUES (@idProspect, @idSource)";
                    using (var insertProvenirCommand = await _connector.CreateCommandAsync(
                        insertProvenirQuery,
                        ("@idProspect", prospect.idProspect),
                        ("@idSource", idSource)))
                    {
                        await insertProvenirCommand.ExecuteNonQueryAsync();
                    }
                }

                // Vérifier et supprimer les sources qui ne sont plus associées
                foreach (string ancienneSource in anciennesSources)
                {
                    if (!prospect.sources.Contains(ancienneSource))
                    {
                        // La source a été supprimée du prospect, vérifier si elle est encore utilisée
                        string selectSourceQuery = "SELECT idSource FROM sources WHERE Nom = @Nom LIMIT 1";
                        int idSource = 0;

                        using (var selectCommand = await _connector.CreateCommandAsync(selectSourceQuery, ("@Nom", ancienneSource)))
                        using (var reader = await selectCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                idSource = reader.GetInt32(0);
                            }
                        }

                        string requeteVerifierAutresProspects = "SELECT COUNT(*) FROM provenir WHERE idSource = @idSource";
                        using (var command = await _connector.CreateCommandAsync(requeteVerifierAutresProspects, ("@idSource", idSource)))
                        {
                            int count = Convert.ToInt32(await command.ExecuteScalarAsync());
                            if (count == 0)
                            {
                                // La source n'est plus utilisée, la supprimer
                                string requeteSupprimerSource = "DELETE FROM sources WHERE idSource = @idSource";
                                using (var deleteCommand = await _connector.CreateCommandAsync(requeteSupprimerSource, ("@idSource", idSource)))
                                {
                                    await deleteCommand.ExecuteNonQueryAsync();
                                }
                            }
                        }
                    }
                }

                apiReponse.Success = 0;
                apiReponse.Message = $"Le prospect {prospect.nom} {prospect.prenom} a bien été modifié.";
                return apiReponse;
            }
            catch (Exception ex)
            {
                apiReponse.Success = 2;
                apiReponse.Message = Ressources.StringsServeur.erreurModifProspect + ex.Message;
                return apiReponse;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }
        }


        


        /// <summary>
        /// Permet de récupérer tous les prospects de la BDD dont l'idStatus est différent de 4.
        /// </summary>
        /// <returns>Liste de tous les prospects.</returns>
        public async Task<IEnumerable<Prospect>> RécupererTousProspects()
        {
            List<Prospect> prospects = new List<Prospect>();

            try
            {
                await _connector.Connection.OpenAsync();

                // Requête SQL pour récupérer tous les prospects dont idStatus est différent de 4
                string query = @"
                    SELECT idProspect, nom, prenom, telephone, dateImport, adresse, codePostal, mail, idStatus 
                    FROM prospects
                    WHERE idStatus != 4";

                // Création de la commande SQL
                var command = await _connector.CreateCommandAsync(query);
                var reader = await command.ExecuteReaderAsync();
                {
                    while (await reader.ReadAsync())
                    {
                        // Créer un objet Prospect pour chaque enregistrement
                        Prospect prospect = new Prospect
                        (
                            reader.GetInt32(0),
                            reader.IsDBNull(1) ? "" : reader.GetString(1),
                            reader.IsDBNull(2) ? "" : reader.GetString(2),
                            reader.GetString(3),
                            reader.IsDBNull(4) ? DateTime.MinValue : DateTime.Parse(reader.GetString(4)),
                            reader.IsDBNull(5) ? "" : reader.GetString(5),
                            reader.IsDBNull(6) ? "" : reader.GetString(6),
                            reader.IsDBNull(7) ? "" : reader.GetString(7),
                            reader.IsDBNull(8) ? Statut.NON_CONTACTE : (Statut)reader.GetInt32(8)
                        );

                        prospects.Add(prospect);
                    }
                }

                // Charger les sources pour chaque prospect
                foreach (var prospect in prospects)
                {
                    string querySources = @"
                        SELECT S.Nom 
                        FROM sources S 
                        INNER JOIN provenir P ON S.idSource = P.idSource 
                        WHERE P.idProspect = @idProspect";

                    var commandSources = await _connector.CreateCommandAsync(querySources, ("@idProspect", prospect.idProspect));
                    var readerSources = await commandSources.ExecuteReaderAsync();
                    
                    while (await readerSources.ReadAsync())
                    {
                        prospect.sources.Add(readerSources.GetString(0));
                    }
                    
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return prospects.AsEnumerable();
        }

        /// <summary>
        /// Méthode pour ajouter un prospect individuellement. Elle gère l'ouverture/fermeture de la connexion si nécessaire.
        /// </summary>
        /// <param name="prospect">Le prospect à ajouter.</param>
        /// <returns>True si l'ajout a réussi, False sinon.</returns>
        /// /// <exception cref="ArgumentException">
        /// Levée si l'un des champs obligatoires (nom, prénom, telephone) est vide ou nul.
        /// </exception>
        public async Task<ApiReponse> AjouterProspect(Prospect prospect)
        {
            ApiReponse apiReponse = new ApiReponse()
            {
                Success = 3,
                Message = "Erreur lors de l'ajout du prospect."
            };
            bool result = false;

            try
            {
                await _connector.Connection.OpenAsync();


                // Vérifier si les champs obligatoires sont valides
                if (string.IsNullOrWhiteSpace(prospect.nom))
                {
                    throw new ArgumentException(Ressources.StringsServeur.erreurNomProspectVide);
                }

                if (string.IsNullOrWhiteSpace(prospect.prenom))
                {
                    throw new ArgumentException(Ressources.StringsServeur.erreurNomProspectVide);
                }

                if (string.IsNullOrWhiteSpace(prospect.telephone))
                {
                    throw new ArgumentException(Ressources.StringsServeur.erreurTelVide);
                }

                // Vérifier si le prospect existe déjà en liste noire
                string hashTelephone = ServiceChiffrement.HashSHA256(sel2 + prospect.telephone);
                string queryListeNoire = @"
                    SELECT 1 
                    FROM prospects 
                    WHERE telephone = @hashTelephone AND idStatus = 4"; // 4 = Liste noire

                using (var command = await _connector.CreateCommandAsync(queryListeNoire, ("@hashTelephone", hashTelephone)))
                {
                    var resultListeNoire = await command.ExecuteScalarAsync();
                    if (resultListeNoire != null)
                    {
                        
                        apiReponse.Success = 1; // Le prospect est déjà en liste noire
                        apiReponse.Message = "Un prospect ayant ce numéro (" + prospect.telephone + ") est déjà présent dans la liste noire.";
                    }
                }
                if (apiReponse.Success != 1)
                {


                    // Insérer le prospect dans la table `prospects` seulement s'il n'existe pas déjà (basé sur le téléphone)
                    string insertProspectQuery = @"
                    INSERT INTO prospects 
                    (nom, prenom, telephone, dateImport, idStatus, adresse, codePostal, mail) 
                    VALUES 
                    (@nom, @prenom, @telephone, @dateImport, @idStatus, @adresse, @codePostal, @mail) 
                    ON CONFLICT (telephone) DO NOTHING;
                    ";

                    using (var command = await _connector.CreateCommandAsync(
                               insertProspectQuery,
                               ("@nom", prospect.nom),
                               ("@prenom", prospect.prenom),
                               ("@telephone", prospect.telephone),
                               ("@dateImport", prospect.dateImport),
                               ("@idStatus", prospect.statut),
                               ("@adresse", prospect.adresse),
                               ("@codePostal", prospect.codePostal),
                               ("@mail", prospect.mail)))
                    {
                        // Exécuter l'insertion. Si le prospect existe déjà, cette commande sera ignorée.
                        await command.ExecuteNonQueryAsync();
                    }


                    int idProspect = 0;
                    // Récupérer l'ID du prospect inséré
                    string getLastInsertedIdQuery = @"
                                SELECT idProspect 
                                FROM prospects 
                                WHERE telephone = @telephone
                                LIMIT 1;
                                ";

                    prospect.idProspect = await RecupererIdProspect(prospect.telephone);
                    await _sourceDAO.AjouterSourceProspect(prospect);

                    result = true;
                    apiReponse.Success = 0;
                    apiReponse.Message = "Le prospect " + prospect.telephone + " (" + prospect.nom + " " + prospect.prenom + ") à été ajouté avec succès.";
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return apiReponse;
        }


        private async Task<int> RecupererIdProspect(string telephone)
        {
            string selectQuery = @"SELECT idProspect FROM prospects WHERE telephone = @telephone LIMIT 1";

            using (var command = await _connector.CreateCommandAsync(selectQuery, ("@telephone", telephone)))
            {
                var result = await command.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }


        private async Task<int> RecupererStatutProspect(int id)
        {
            string query = @"SELECT idStatus FROM prospects WHERE idProspect = @idProspect";

            using (var command = await _connector.CreateCommandAsync(query, ("@idProspect", id)))
            {
                var result = await command.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }


        /// <summary>
        /// Récupère un prospect à partir de son adresse email.
        /// </summary>
        /// <param name="email">Adresse email du prospect.</param>
        /// <returns>Le prospect correspondant ou null s'il n'est pas trouvé.</returns>
        public async Task<Prospect?> RecupererProspectParEmail(string email)
        {
            Prospect? prospect = null;

            string query = @"
                SELECT idProspect, nom, prenom, telephone, adresse, codePostal, mail, idStatus
                FROM Prospects
                WHERE mail = @mail";

            try
            {
                await _connector.Connection.OpenAsync();
                using (var command = await _connector.CreateCommandAsync(query, ("@mail", email)))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        prospect = new Prospect
                        {
                            idProspect = reader.GetInt32(reader.GetOrdinal("idProspect")),
                            nom = reader.GetString(reader.GetOrdinal("nom")),
                            prenom = reader.GetString(reader.GetOrdinal("prenom")),
                            telephone = reader.IsDBNull(reader.GetOrdinal("telephone")) ? null : reader.GetString(reader.GetOrdinal("telephone")),
                            adresse = reader.IsDBNull(reader.GetOrdinal("adresse")) ? null : reader.GetString(reader.GetOrdinal("adresse")),
                            codePostal = reader.IsDBNull(reader.GetOrdinal("codePostal")) ? null : reader.GetString(reader.GetOrdinal("codePostal")),
                            mail = reader.IsDBNull(reader.GetOrdinal("mail")) ? null : reader.GetString(reader.GetOrdinal("mail")),
                            statut = (Statut)reader.GetInt32(reader.GetOrdinal("idStatus"))
                        };
                    }
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return prospect;
        }

        public async Task<Prospect> RecupererProspectParId(int id)
        {
            Prospect? prospect = null;

            string query = @"
                SELECT idProspect, nom, prenom, telephone, adresse, codePostal, mail, idStatus
                FROM Prospects
                WHERE idProspetc = @id";

            try
            {
                await _connector.Connection.OpenAsync();
                using (var command = await _connector.CreateCommandAsync(query, ("@id", id)))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        prospect = new Prospect
                        {
                            idProspect = reader.GetInt32(reader.GetOrdinal("idProspect")),
                            nom = reader.GetString(reader.GetOrdinal("nom")),
                            prenom = reader.GetString(reader.GetOrdinal("prenom")),
                            telephone = reader.IsDBNull(reader.GetOrdinal("telephone")) ? null : reader.GetString(reader.GetOrdinal("telephone")),
                            adresse = reader.IsDBNull(reader.GetOrdinal("adresse")) ? null : reader.GetString(reader.GetOrdinal("adresse")),
                            codePostal = reader.IsDBNull(reader.GetOrdinal("codePostal")) ? null : reader.GetString(reader.GetOrdinal("codePostal")),
                            mail = reader.IsDBNull(reader.GetOrdinal("mail")) ? null : reader.GetString(reader.GetOrdinal("mail")),
                            statut = (Statut)reader.GetInt32(reader.GetOrdinal("idStatus"))
                        };
                    }
                }
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }

            return prospect;
        }
    }
}

