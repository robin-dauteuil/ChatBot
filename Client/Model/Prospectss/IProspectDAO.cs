using Client.Reseau;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Prospectss
{
    /// <summary>
    /// Interface définissant les méthodes pour gérer les prospects sur le serveur.
    /// </summary>
    public interface IProspectDAO
    {
        /// <summary>
        /// Ajoute un prospect sur le serveur.
        /// </summary>
        /// <param name="prospect">Le prospect à ajouter.</param>
        /// <returns>Retourne true si l'ajout est réussi, false sinon.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de l'ajout du prospect.</exception>
        Task<ApiReponse> AjouterProspect(Prospect? prospect);

        /// <summary>
        /// Modifie un prospect existant sur le serveur.
        /// </summary>
        /// <param name="prospect">Le prospect avec les informations modifiées.</param>
        /// <returns>Retourne un objet <see cref="ApiReponse"/> contenant les informations sur la réussite ou l'échec de la modification.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de la modification du prospect.</exception>
        Task<ApiReponse> ModifierProspect(Prospect prospect);

        /// <summary>
        /// Récupère tous les prospects du serveur.
        /// </summary>
        /// <returns>Une collection de prospects, ou null en cas d'échec de la désérialisation.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de la récupération des prospects.</exception>
        Task<IEnumerable<Prospect>?> RecupererTousProspects();

        /// <summary>
        /// Supprime un prospect sur le serveur.
        /// </summary>
        /// <param name="prospect">Le prospect à supprimer.</param>
        /// <returns>Retourne true si la suppression est réussie, false sinon.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de la suppression du prospect.</exception>
        Task<bool> SupprimerProspect(Prospect prospect);

        /// <summary>
        /// Récupère les sources associées à un prospect par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant du prospect.</param>
        /// <returns>Une liste de chaînes de caractères représentant les sources du prospect.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de la récupération des sources.</exception>
        Task<List<string>> RecupererSourcesDeProspect(int id);

        /// <summary>
        /// Importe une liste de prospects sur le serveur.
        /// </summary>
        /// <param name="prospects">Liste des prospects à importer.</param>
        /// <returns>Retourne un objet <see cref="ApiReponse"/> contenant les informations sur la réussite ou l'échec de l'importation.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de l'importation des prospects.</exception>
        Task<ApiReponse> ImporterProspects(List<Prospect> prospects);

        /// <summary>
        /// Ajoute un prospect à la liste noire sur le serveur.
        /// </summary>
        /// <param name="id">L'identifiant du prospect à ajouter à la liste noire.</param>
        /// <returns>Retourne un objet <see cref="ApiReponse"/> contenant les informations sur la réussite ou l'échec de l'opération.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de l'ajout du prospect à la liste noire.</exception>
        Task<ApiReponse> AjouterListeNoireProspect(int id);

        /// <summary>
        /// Retire un prospect de la liste noire sur le serveur.
        /// </summary>
        /// <param name="numTel">Le numéro de téléphone d'un prospect à retirer de la liste noire.</param>
        /// <returns>Retourne un objet <see cref="ApiReponse"/> contenant les informations sur la réussite ou l'échec de l'opération.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors du retrait du prospect de la liste noire.</exception>
        Task<ApiReponse> RetirerListeNoireProspect(string numTel);

        /// <summary>
        /// Récupère toutes les sources disponibles sur le serveur.
        /// </summary>
        /// <returns>Une liste de chaînes de caractères représentant toutes les sources disponibles.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de la récupération des sources.</exception>
        Task<List<string>> RecupererToutesSources();

        /// <summary>
        /// Supprime une liste de prospects sur le serveur.
        /// </summary>
        /// <param name="prospects">Liste des prospects à supprimer.</param>
        /// <returns>Retourne true si la suppression est réussie, false sinon.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de la suppression de la liste de prospects.</exception>
        Task<bool> SupprimerListProspects(List<Prospect> prospects);

        /// <summary>
        /// Ajoute une source à un prospect sur le serveur.
        /// </summary>
        /// <param name="prospect">Le prospect auquel la source sera ajoutée.</param>
        /// <returns>Retourne true si l'ajout est réussi, false sinon.</returns>
        /// <exception cref="ExceptionReseau">Levée en cas d'erreur réseau lors de l'ajout de la source au prospect.</exception>
        Task<bool> AjouterSourceProspect(Prospect prospect);
    }
}
