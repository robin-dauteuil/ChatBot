using Serveur.Model.Conversations;
using System;
using System.Collections.Generic;

namespace Serveur.Model.Prospects
{
    /// <summary>
    /// Représente un prospect dans le système.
    /// Contient les informations personnelles et professionnelles du prospect, ainsi que ses conversations et sources associées.
    /// </summary>
    public class Prospect
    {
        // Champs privés
        private int _idProspect = 0;
        private string? _nom;
        private string? _prenom;
        private string _telephone;
        private DateTime? _dateImport;
        private Statut _statut = Statut.NON_CONTACTE;
        private string _adresse = "";
        private string _codePostal = "";
        private string _mail = "";
        private List<string> _sources;
        private List<Conversation> _conversations = new List<Conversation>();

        // Propriétés publiques

        /// <summary>
        /// Identifiant unique du prospect.
        /// </summary>
        public int idProspect { get => _idProspect; set => _idProspect = value; }

        /// <summary>
        /// Nom du prospect.
        /// </summary>
        public string? nom { get => _nom; set => _nom = value; }

        /// <summary>
        /// Prénom du prospect.
        /// </summary>
        public string? prenom { get => _prenom; set => _prenom = value; }

        /// <summary>
        /// Numéro de téléphone du prospect.
        /// </summary>
        public string telephone { get => _telephone; set => _telephone = value; }

        /// <summary>
        /// Date d'importation du prospect dans le système.
        /// </summary>
        public DateTime? dateImport { get => _dateImport; set => _dateImport = value; }

        /// <summary>
        /// Statut du prospect (e.g., NON_CONTACTE, EN_COURS, ACCEPTE, REFUSE, LISTE_NOIRE).
        /// </summary>
        public Statut statut { get => _statut; set => _statut = value; }

        /// <summary>
        /// Adresse du prospect.
        /// </summary>
        public string adresse { get => _adresse; set => _adresse = value; }

        /// <summary>
        /// Code postal du prospect.
        /// </summary>
        public string codePostal { get => _codePostal; set => _codePostal = value; }

        /// <summary>
        /// Adresse email du prospect.
        /// </summary>
        public string mail { get => _mail; set => _mail = value; }

        /// <summary>
        /// Liste des sources associées au prospect.
        /// </summary>
        public List<string> sources { get => _sources; set => _sources = value; }

        /// <summary>
        /// Liste des conversations associées au prospect.
        /// </summary>
        public List<Conversation> conversations { get => _conversations; set => _conversations = value; }

        // Constructeurs

        /// <summary>
        /// Constructeur paramétré permettant de créer un prospect avec toutes ses informations.
        /// </summary>
        /// <param name="id">Identifiant unique du prospect.</param>
        /// <param name="nom">Nom du prospect.</param>
        /// <param name="prenom">Prénom du prospect.</param>
        /// <param name="telephone">Numéro de téléphone du prospect.</param>
        /// <param name="dateImport">Date d'importation du prospect.</param>
        /// <param name="adresse">Adresse du prospect (facultatif).</param>
        /// <param name="codePostal">Code postal du prospect (facultatif).</param>
        /// <param name="mail">Adresse email du prospect (facultatif).</param>
        /// <param name="statut">Statut du prospect (par défaut NON_CONTACTE).</param>
        public Prospect(int id, string? nom, string? prenom, string telephone, DateTime? dateImport, string adresse = "", string codePostal = "", string mail = "", Statut statut = Statut.NON_CONTACTE)
        {
            idProspect = id;
            this.nom = nom;
            this.prenom = prenom;
            this.telephone = telephone;
            this.dateImport = dateImport;
            this.statut = statut;
            this.adresse = adresse;
            this.codePostal = codePostal;
            this.mail = mail;
            sources = new List<string>();
            conversations = new List<Conversation>();
        }

        /// <summary>
        /// Constructeur par défaut (utilisé pour la sérialisation/désérialisation).
        /// Initialise les listes des sources et conversations comme vides.
        /// </summary>
        public Prospect()
        {
            sources = new List<string>();
            conversations = new List<Conversation>();
        }
    }
}
