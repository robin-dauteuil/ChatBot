using Serveur.Model.Prospects;
using Serveur.Model.Scenarios;
using System;

namespace Serveur.ChatBotProj
{
    /// <summary>
    /// Classe principale représentant le chatbot. 
    /// Elle gère la logique pour déterminer la prochaine question à poser dans un scénario.
    /// </summary>
    internal class ChatBot
    {

        private  Dictionary<EtatReponse, Statut> _etatReponseToStatutMap;

        public ChatBot()
        {
            _etatReponseToStatutMap = InitialiserMapping();
        }

        /// <summary>
        /// Récupère la question suivante dans le scénario en fonction de la réponse donnée.
        /// </summary>
        /// <param name="question">La question actuelle dans le scénario.</param>
        /// <param name="reponse">La réponse donnée par le prospect ou l'utilisateur.</param>
        /// <returns>La prochaine question à poser dans le scénario.</returns>
        /// <exception cref="ExceptionFinScenario">
        /// Levée si la question actuelle n'a pas de transitions valides ou si la réponse indique la fin du scénario.
        /// </exception>
        public Question RecupererQuestionSuivante(Question question, string reponse)
        {
            // Utilise la méthode de la classe Question pour déterminer la prochaine question
            return question.PasserSuivante(reponse);
        }


        /// <summary>
        /// Initialise le dictionnaire de mapping entre EtatReponse et Statut.
        /// </summary>
        /// <returns>Un dictionnaire contenant le mapping initialisé.</returns>
        private Dictionary<EtatReponse, Statut> InitialiserMapping()
        {
            return new Dictionary<EtatReponse, Statut>
            {
                { EtatReponse.ACCORD, Statut.ACCEPTE },
                { EtatReponse.REFUS, Statut.REFUSE },
                { EtatReponse.NEUTRE, Statut.EN_COURS },
            };
        }


        /// <summary>
        /// Met à jour le statut d'un prospect uniquement si l'état de réponse est Accord ou Refus.
        /// </summary>
        /// <param name="etatReponse">L'état de la réponse.</param>
        /// <param name="prospect">Le prospect à mettre à jour.</param>
        /// <returns>True si le statut a été mis à jour, False sinon.</returns>
        public bool MettreAJourStatutSiNecessaire(EtatReponse etatReponse, Prospect prospect)
        {
            bool changementStatut = false;
            if (_etatReponseToStatutMap.TryGetValue(etatReponse, out var statut))
            {
                if (etatReponse == EtatReponse.ACCORD || etatReponse == EtatReponse.REFUS)
                {
                    prospect.statut = statut;
                    changementStatut = true; // Statut mis à jour
                }
            }

            return changementStatut;
        }




    }
}
