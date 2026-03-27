using Serveur.Model.Conversations.ExceptionConversation;
using Serveur.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace Serveur.Model.Scenarios
{
    /// <summary>
    /// Représente une question dans un scénario de chatbot, avec ses transitions vers d'autres questions.
    /// </summary>
    public class Question
    {
        private int _id;
        private Dictionary<Reponse, Question> _transitions;

        private string _message;
        private int _profondeur;




        /// <summary>
        /// Obtient ou définit le message associé à cette question.
        /// </summary>
        public string message
        {
            get => _message;
            set => _message = value;
        }

        /// <summary>
        /// Obtient ou définit les transitions de la question, mappant une réponse à une autre question.
        /// </summary>
        [JsonConverter(typeof(ConvertisseurDictionnaireReponseQuestion))]
        public Dictionary<Reponse, Question> transitions
        {
            get => _transitions;
            set => _transitions = value;
        }

        /// <summary>
        /// Obtient ou définit l'identifiant unique de la question.
        /// </summary>
        public int id
        {
            get => _id;
            set => _id = value;
        }

        /// <summary>
        /// Obtient ou définit la profondeur de la question dans l'arbre de questions.
        /// </summary>
        public int profondeur
        {
            get => _profondeur;
            set => _profondeur = value;
        }

        /// <summary>
        /// Passe à la question suivante en fonction de la réponse donnée.
        /// </summary>
        /// <param name="reponse">La réponse fournie par l'utilisateur.</param>
        /// <returns>La question suivante à afficher.</returns>
        /// <exception cref="ExceptionFinScenario">Lancée si la conversation est terminée ou si la réponse est "STOP".</exception>
        public Question PasserSuivante(string reponseMessage)
        {
            VerifierFinConversation(reponseMessage);

            Question prochaineQuestion = this;

            Reponse reponseCorrespondante = _transitions.Keys.FirstOrDefault(r => string.Equals(r.message, reponseMessage, StringComparison.OrdinalIgnoreCase));


            // Si aucune réponse correspondante n'est trouvée, rechercher la transition par défaut
            if (reponseCorrespondante == null)
            {
                reponseCorrespondante = _transitions.Keys
                    .FirstOrDefault(r => string.Equals(r.message, Ressources.StringsServeur.TOUTES, StringComparison.OrdinalIgnoreCase));
            }

            
            return reponseCorrespondante != null && _transitions.ContainsKey(reponseCorrespondante)
                ? _transitions[reponseCorrespondante]
                : this;
        }


        // <summary>
        /// Récupère l'état de la réponse correspondante pour un message donné.
        /// </summary>
        /// <param name="reponseMessage">Le message de la réponse.</param>
        /// <returns>L'état de la réponse si trouvé, sinon null.</returns>
        public EtatReponse ObtenirEtatReponse(string reponseMessage)
        {
            // Initialiser avec la valeur par défaut de l'énumération
            EtatReponse etatReponse = default;

            // Vérifier si un état existe pour la réponse spécifiée
            var reponseCorrespondante = _transitions.Keys
                .FirstOrDefault(r => string.Equals(r.message, reponseMessage, StringComparison.OrdinalIgnoreCase));

            if (reponseCorrespondante != null && reponseCorrespondante.etat != default)
            {
                etatReponse = reponseCorrespondante.etat;
            }
            else
            {
                // Vérifier si un état existe pour le cas où toutes les réponses sont possibles
                var transitionParDefaut = _transitions.Keys
                    .FirstOrDefault(r => string.Equals(r.message, Ressources.StringsServeur.TOUTES, StringComparison.OrdinalIgnoreCase));

                if (transitionParDefaut != null && transitionParDefaut.etat != default)
                {
                    etatReponse = transitionParDefaut.etat;
                }
            }

            return etatReponse;
        }

        /// <summary>
        /// Vérifie si la conversation doit se terminer en fonction de la réponse.
        /// </summary>
        /// <param name="reponse">La réponse donnée par l'utilisateur.</param>
        /// <exception cref="ExceptionFinScenario">Lancée si aucune transition n'est disponible ou si la réponse est "STOP".</exception>
        private void VerifierFinConversation(string reponse)
        {
            // Vérifie si aucune transition n'est définie
            if (!this._transitions.Any())
            {
                throw new ExceptionFinScenario();
            }

            // Vérifie si toutes les transitions ont une question associée
            if (this._transitions.Values.All(question => question == null))
            {
                throw new ExceptionFinScenario();
            }

            // Vérifie si la réponse donnée est une commande pour arrêter
            if (string.Equals(reponse, Ressources.StringsServeur.STOP, StringComparison.OrdinalIgnoreCase))
            {
                throw new ExceptionReponseStop();
            }

            // Vérifie si la question associée à la réponse donnée est nulle
            var reponseCorrespondante = this._transitions.Keys.FirstOrDefault(
                r => string.Equals(r.message.Trim().ToUpper(), reponse.Trim().ToUpper(), StringComparison.OrdinalIgnoreCase));

            if (reponseCorrespondante != null && this._transitions[reponseCorrespondante] == null)
            {
                throw new ExceptionFinScenario();
            }
        }

        /// <summary>
        /// Ajoute une transition entre cette question et une autre question, basée sur une réponse donnée.
        /// </summary>
        /// <param name="reponse">La réponse associée à la transition.</param>
        /// <param name="question">La question vers laquelle la transition conduit.</param>
        public void AjouterTransition(Reponse reponse, Question question)
        {
            _transitions.Add(reponse, question);
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Question"/> avec un message donné.
        /// </summary>
        /// <param name="message">Le message associé à la question.</param>
        public Question(string message)
        {
            this.message = message;
            this._transitions = new Dictionary<Reponse, Question>();
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Question"/> avec un message et un identifiant donnés.
        /// </summary>
        /// <param name="message">message de la question</param>
        /// <param name="id">int id</param>
        public Question(string message, int id = 0)
        {
            this._id = id;

            this._message = message;
            this._transitions = new Dictionary<Reponse, Question>();
        }



        /// <summary>
        /// Renvoie une chaîne formatée contenant le message de la question
        /// et les possibilités de réponses, ou juste le message s'il n'y a pas de transitions.
        /// </summary>
        /// <returns>un tableau de string, 1er emplacement est la question, les suivants sont les reponses possibles.</returns>
        public List<string> ObtenirMessageFormateAvecReponsesPossibles()
        {
            // Définir la base du message formaté avec le message de la question
            List<string> messageEtReponses;
            messageEtReponses = new List<string> { this._message };

            // Ajouter les réponses possibles s'il y a des transitions
            if (_transitions.Any())
            {
                // Formater uniquement les messages des réponses
                List<string> listeReponses = new List<string>();
                listeReponses.AddRange(this.ObtenirReponsesPossibles());
                messageEtReponses.AddRange(listeReponses);
            }

            // Retourner le message formaté
            return messageEtReponses;
        }

        /// <summary>
        /// Renvoie la liste des réponses possibles pour cette question.
        /// </summary>
        /// <returns></returns>
        public List<string> ObtenirReponsesPossibles()
        {
            return this._transitions.Keys.Select(r => r.message).ToList();
        }


        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="Question"/>.
        /// </summary>
        public Question()
        {
            this.id = 0;
            this._message = "";
            this._transitions = new Dictionary<Reponse, Question>();
        }

    }
}
