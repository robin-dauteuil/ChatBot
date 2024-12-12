using System.Text.Json.Serialization;
using System.Text.Json;
using Serveur.Model.Scenarios;

namespace Serveur.Services
{
    /// <summary>
    /// Convertisseur personnalisé pour gérer la sérialisation et la désérialisation
    /// des dictionnaires contenant des objets Reponse comme clés.
    /// </summary>
    public class ConvertisseurDictionnaireReponseQuestion : JsonConverter<Dictionary<Reponse, Question>>
    {
        /// <summary>
        /// Désérialise un dictionnaire JSON où les clés sont des chaînes et les valeurs des objets Question,
        /// pour recréer un dictionnaire avec des objets Reponse comme clés.
        /// </summary>
        /// <param name="lecteur">Lecteur JSON qui pointe sur le contenu à désérialiser.</param>
        /// <param name="typeCible">Type de l'objet cible (ici Dictionary<Reponse, Question>).</param>
        /// <param name="options">Options de sérialisation JSON.</param>
        /// <returns>Un dictionnaire où les clés sont des objets Reponse et les valeurs des objets Question.</returns>
        public override Dictionary<Reponse, Question> Read(ref Utf8JsonReader lecteur, Type typeCible, JsonSerializerOptions options)
        {
            // Dictionnaire final contenant des objets Reponse comme clés
            var dictionnaire = new Dictionary<Reponse, Question>();

            // Désérialise d'abord le JSON en un dictionnaire temporaire avec des clés sous forme de chaînes
            var dictionnaireTemporaire = JsonSerializer.Deserialize<Dictionary<string, Question>>(ref lecteur, options);

            // Parcourt chaque paire clé-valeur dans le dictionnaire temporaire
            foreach (var paire in dictionnaireTemporaire)
            {
                // Divise la clé chaîne pour extraire l'état et le message
                var morceauxReponse = paire.Key.Split(':');
                var etat = Enum.Parse<EtatReponse>(morceauxReponse[0]); // Premier morceau : l'état
                var message = morceauxReponse[1]; // Deuxième morceau : le message

                // Reconstruit l'objet Reponse
                var reponse = new Reponse(message, etat);

                // Ajoute l'entrée au dictionnaire final
                dictionnaire[reponse] = paire.Value;
            }

            return dictionnaire;
        }

        /// <summary>
        /// Sérialise un dictionnaire contenant des objets Reponse comme clés et des objets Question comme valeurs
        /// en un dictionnaire JSON avec des clés sous forme de chaînes.
        /// </summary>
        /// <param name="ecrivain">Écrivain JSON utilisé pour écrire les données.</param>
        /// <param name="valeur">Dictionnaire à sérialiser.</param>
        /// <param name="options">Options de sérialisation JSON.</param>
        public override void Write(Utf8JsonWriter ecrivain, Dictionary<Reponse, Question> valeur, JsonSerializerOptions options)
        {
            // Dictionnaire temporaire pour convertir les clés Reponse en chaînes
            var dictionnaireTemporaire = new Dictionary<string, Question>();

            // Parcourt chaque paire clé-valeur dans le dictionnaire original
            foreach (var paire in valeur)
            {
                // Convertit la clé (Reponse) en chaîne grâce à sa méthode ToString()
                dictionnaireTemporaire[paire.Key.ToString()] = paire.Value;
            }

            // Sérialise le dictionnaire temporaire en JSON
            JsonSerializer.Serialize(ecrivain, dictionnaireTemporaire, options);
        }
    }
}
