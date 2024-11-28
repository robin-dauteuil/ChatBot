
using ChatBotProj;
using Model;
using Serveur.Model.Conversations;

using Serveur.Model.Conversations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serveur.ChatBotProj
{
    public class Campagne
    {

        private int _id;
        private string _nom;
        private DateTime _dateDebut;
        private List<Conversation> _conversations;

        /// <summary>
        /// id de la campagne
        /// </summary>
        public int id
        {
            get
            {
                return _id;
            }
        }

        /// <summary>
        /// Nom de la campagne
        /// </summary>
        public string nom
        {
            get
            {
                return _nom;
            }

            set
            {
                _nom = value;
            }
        }

        /// <summary>
        /// Date de début de la campagne
        /// </summary>
        public DateTime dateDebut
        {
            get
            {
                return _dateDebut;
            }

            set
            {
                _dateDebut = value;
            }
        }

        /// <summary>
        /// Liste des prospects de la campagne
        /// </summary>
        public List<Conversation> conversations
        {
            get
            {
                return _conversations;
            }

            set
            {
                _conversations = value;
            }
        }

        /// <summary>
        /// Constructeur
        /// </summary>
        /// <param name="id"></param>
        /// <param name="nom"></param>
        /// <param name="dateDebut"></param>
        public Campagne(int id, string nom, DateTime dateDebut, List<Conversation> conversations)
        {
            this._id = id;
            this._nom = nom;
            this._dateDebut = dateDebut;
            this._conversations = conversations;
        }
    }
}
