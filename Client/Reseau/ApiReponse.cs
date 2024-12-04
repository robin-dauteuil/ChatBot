using System;

namespace Client.Reseau
{
    /// <summary>
    /// Représente une réponse standard d'une API, contenant un statut de succès, un message, et des données optionnelles.
    /// </summary>
    public class ApiReponse
    {
        /// <summary>
        /// Indique si la requête a réussi (1) ou échoué (0).
        /// </summary>
        public int Success { get; set; }

        /// <summary>
        /// Message d'information ou d'erreur renvoyé par l'API.
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// Données supplémentaires associées à la réponse de l'API.
        /// </summary>
        public object? Data { get; set; }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ApiReponse"/>.
        /// </summary>
        public ApiReponse()
        {
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="ApiReponse"/> avec des valeurs spécifiées.
        /// </summary>
        /// <param name="success">Statut de succès (1 pour succès, 0 pour échec).</param>
        /// <param name="message">Message d'information ou d'erreur.</param>
        /// <param name="data">Données associées à la réponse.</param>
        public ApiReponse(int success, string? message, object? data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        /// <summary>
        /// Vérifie si la réponse indique un succès.
        /// </summary>
        /// <returns>True si la requête a réussi, false sinon.</returns>
        public bool EstSucces()
        {
            return Success == 1;
        }
    }
}
