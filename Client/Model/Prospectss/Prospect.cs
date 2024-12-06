using Client.Model.Conversationss;
using Client.VueModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Prospectss
{
    /// <summary>
    /// classe métier d'un prospect avec toutes ses informations.
    /// </summary>
    public class Prospect : Notificateur

    {
        private int _idProspect;
        private string? _nom;
        private string? _prenom;
        private string _telephone;
        private DateTime? _dateImport;
        private Statut _statut;
        private string _adresse;
        private string _codePostal;
        private string _mail;
        private List<string> _sources;
        private List<Conversation> _conversations;

        /// <summary>
        /// l'id du prospect
        /// </summary>
        public int idProspect { get => _idProspect; set => _idProspect = value; }

        /// <summary>
        /// le nom du prospect
        /// </summary>
        public string? nom { get => _nom; set => _nom = value; }

        /// <summary>
        /// le prenom du prospect
        /// </summary>
        public string? prenom { get => _prenom; set => _prenom = value; }

        /// <summary>
        /// le numéro telephone du prospect
        /// </summary>
        public string telephone { get => _telephone; set => _telephone = value; }

        /// <summary>
        /// la date d'importation du prospect
        /// </summary>
        public DateTime? dateImport { get => _dateImport; set => _dateImport = value; }

        /// <summary>
        /// le statut du prospect (enum)
        /// </summary>
        public Statut statut { get => _statut; set => _statut = value; }

        /// <summary>
        /// l'adresse du prospect
        /// </summary>
        public string adresse { get => _adresse; set => _adresse = value; }

        /// <summary>
        /// le code postal du prospect
        /// </summary>
        public string codePostal { get => _codePostal; set => _codePostal = value; }

        /// <summary>
        /// le mail du prospect
        /// </summary>
        public string mail { get => _mail; set => _mail = value; }

        /// <summary>
        /// la liste des sources que le prospect a
        /// </summary>
        public List<string> sources { get => _sources; set => _sources = value; }

        /// <summary>
        /// la liste des conversations que le prospect a
        /// </summary>
        public List<Conversation> conversations { get => _conversations; set => _conversations = value; }


        /// <summary>
        /// Constructeur d'un prospect contenant tout ses paramètres, avec les champs non obligatoire en nullable.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nom"></param>
        /// <param name="prenom"></param>
        /// <param name="telephone"></param>
        /// <param name="dateImport"></param>
        /// <param name="adresse"></param>
        /// <param name="codePostal"></param>
        /// <param name="mail"></param>
        /// <param name="statut"></param>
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
        /// Constructeur par défaut pour la sérialisation/désérialisation
        /// </summary>
        public Prospect()
        {
            sources = new List<string>();
            conversations = new List<Conversation>();
        }
    }
}
