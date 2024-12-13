using Serveur.Data.ConnexionBDD;
using Serveur.Model.Prospects;

namespace Serveur.Data.ProspectsDAOs
{
    /// <summary>
    /// Classe DAO pour la suppression de prospects dans la base de données.
    /// </summary>
    public class SupprimerProspectDAO : ISupprimerProspectDAO
    {

        private IBDDConnector _connector;

        /// <summary>
        /// Constructeur de la classe SupprimerProspectDAO.
        /// </summary>
        /// <param name="connector">connecteur à la bdd pour initialiser des DbCommand</param>
        public SupprimerProspectDAO(IBDDConnector connector)
        {
            _connector = connector;
        }


        /// <summary>
        /// Supprime une liste de prospects de la base de données.
        /// </summary>
        /// <param name="ids">liste d'ids à supprimer</param>
        /// <returns>vrai si a reussi</returns>
        public async Task<bool> SupprimerListProspects(List<int> ids)
        {
            bool result = true;
            foreach (int id in ids)
            {
                if (!await this.SupprimerProspect(id)) { result = false; }
            }

            return result;
        }

        /// <summary>
        /// Supprime un prospect de la base de données.
        /// </summary>
        /// <param name="id">L'ID du prospect à supprimer.</param>
        /// <returns>True si la suppression a réussi, False sinon.</returns>
        public async Task<bool> SupprimerProspect(int id)
        {
            try
            {
                await _connector.Connection.OpenAsync();

                // Étape 1 : Récupérer les IDs des conversations associées au prospect
                List<int> idConversations = new List<int>();
                string requeteRecupererConversations = "SELECT idConversation FROM Conversations WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteRecupererConversations, ("@idProspect", id)))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        idConversations.Add(reader.GetInt32(0));
                    }
                }

                // Étape 2 : Supprimer les messages associés aux conversations
                foreach (int idConversation in idConversations)
                {
                    string requeteSupprimerMessages = "DELETE FROM Messages WHERE idConversation = @idConversation";
                    using (var command = await _connector.CreateCommandAsync(requeteSupprimerMessages, ("@idConversation", idConversation)))
                    {
                        await command.ExecuteNonQueryAsync();
                    }
                }

                // Étape 3 : Supprimer les conversations associées au prospect
                string requeteSupprimerConversations = "DELETE FROM Conversations WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteSupprimerConversations, ("@idProspect", id)))
                {
                    await command.ExecuteNonQueryAsync();
                }

                // Étape 4 : Récupérer les IDs des sources associées au prospect
                List<int> idSources = new List<int>();
                string requeteRecupererSources = "SELECT idSource FROM provenir WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteRecupererSources, ("@idProspect", id)))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        idSources.Add(reader.GetInt32(0));
                    }
                }

                // Étape 5 : Supprimer les associations du prospect dans la table `Provenir`
                string requeteSupprimerAssociations = "DELETE FROM provenir WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteSupprimerAssociations, ("@idProspect", id)))
                {
                    await command.ExecuteNonQueryAsync();
                }

                // Étape 6 : Supprimer le prospect de la table `Prospects`
                string requeteSupprimerProspect = "DELETE FROM prospects WHERE idProspect = @idProspect";
                using (var command = await _connector.CreateCommandAsync(requeteSupprimerProspect, ("@idProspect", id)))
                {
                    await command.ExecuteNonQueryAsync();
                }

                // Étape 7 : Vérifier et supprimer les sources orphelines
                string requeteVerifierAutresProspects = "SELECT COUNT(*) FROM provenir WHERE idSource = @idSource";
                string requeteSupprimerSource = "DELETE FROM sources WHERE idSource = @idSource";

                foreach (int idSource in idSources)
                {
                    using (var command = await _connector.CreateCommandAsync(requeteVerifierAutresProspects, ("@idSource", idSource)))
                    {
                        int count = Convert.ToInt32(await command.ExecuteScalarAsync());
                        if (count == 0)
                        {
                            using (var deleteCommand = await _connector.CreateCommandAsync(requeteSupprimerSource, ("@idSource", idSource)))
                            {
                                await deleteCommand.ExecuteNonQueryAsync();
                            }
                        }
                    }
                }

                return true;
            }
            finally
            {
                await _connector.Connection.CloseAsync();
            }
        }
    }
}
