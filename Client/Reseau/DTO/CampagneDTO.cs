using System.Collections.Generic;
using Client.Model.Scenarioss;
using Client.Model.Prospectss;

namespace Client.Model.Campagness
{
    /// <summary>
    /// Objet de transfert de données représentant une campagne avec un scénario, une liste de prospects, et un nom.
    /// </summary>
    public class CampagneDTO
    {
        /// <summary>
        /// Obtient ou définit le scénario associé à la campagne.
        /// </summary>
        public Scenario Scenario { get; set; }

        /// <summary>
        /// Obtient ou définit la liste des prospects ciblés par la campagne.
        /// </summary>
        public List<Prospect> Prospects { get; set; }

        /// <summary>
        /// Obtient ou définit le nom de la campagne.
        /// </summary>
        public string NomCampagne { get; set; }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CampagneDTO"/> avec des valeurs par défaut.
        /// </summary>
        public CampagneDTO()
        {
            Scenario = new Scenario();
            Prospects = new List<Prospect>();
            NomCampagne = string.Empty;
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="CampagneDTO"/> avec des valeurs spécifiées.
        /// </summary>
        /// <param name="scenario">Le scénario associé à la campagne.</param>
        /// <param name="prospects">La liste des prospects ciblés.</param>
        /// <param name="nomCampagne">Le nom de la campagne.</param>
        public CampagneDTO(Scenario scenario, List<Prospect> prospects, string nomCampagne)
        {
            Scenario = scenario;
            Prospects = prospects;
            NomCampagne = nomCampagne;
        }
    }
}
