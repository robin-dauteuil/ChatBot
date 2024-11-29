<<<<<<<< HEAD:Serveur/Model/Prospects/Prospect.cs
﻿using Serveur.Model.Conversations;
using System;
using System.Collections.Generic;
========
﻿using Client.Model.Conversationss;
using Client.VueModel;
>>>>>>>> beef3b063aeb982c808d685d79abf9c7c261e3ca:Client/Model/Prospectss/Prospect.cs
using System.ComponentModel;

<<<<<<<< HEAD:Serveur/Model/Prospects/Prospect.cs
namespace Serveur.Model.Prospects
========
namespace Client.Model.Prospectss
>>>>>>>> beef3b063aeb982c808d685d79abf9c7c261e3ca:Client/Model/Prospectss/Prospect.cs
{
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

        public int idProspect { get => _idProspect; set => _idProspect = value; }
        public string? nom { get => _nom; set => _nom = value; }
        public string? prenom { get => _prenom; set => _prenom = value; }
        public string telephone { get => _telephone; set => _telephone = value; }
        public DateTime? dateImport { get => _dateImport; set => _dateImport = value; }
        public Statut statut { get => _statut; set => _statut = value; }
        public string adresse { get => _adresse; set => _adresse = value; }
        public string codePostal { get => _codePostal; set => _codePostal = value; }
        public string mail { get => _mail; set => _mail = value; }
        public List<string> sources { get => _sources; set => _sources = value; }
        public List<Conversation> conversations { get => _conversations; set => _conversations = value; }


        // Constructeur paramétré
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
<<<<<<<< HEAD:Serveur/Model/Prospects/Prospect.cs
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
========
>>>>>>>> beef3b063aeb982c808d685d79abf9c7c261e3ca:Client/Model/Prospectss/Prospect.cs
        }
    }
}
