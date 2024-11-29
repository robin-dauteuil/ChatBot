using ChatBotProj;
using Serveur.ChatBotProj;
using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;


namespace Serveur.Data
{
    /// <summary>
    /// Classe Data Transfer Object utilisée pour transférer les données nécessaires à la création et au déclenchement d'une campagne.
    /// </summary>
    public class CampagneDTO
    {
        /// <summary>
        /// Scénario associé à la campagne.
        /// </summary>
        public Scenario Scenario { get; set; }

        /// <summary>
        /// Liste des prospects ciblés par la campagne.
        /// </summary>
        public List<Prospect> Prospects { get; set; }

        /// <summary>
        /// Nom de la campagne.
        /// </summary>
        public string NomCampagne { get; set; }
    }

}