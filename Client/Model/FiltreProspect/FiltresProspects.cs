using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.FiltreProspect
{
    /// <summary>
    /// Classe qui centralise tous les filtres pour la recherche de prospects.
    /// Elle permet de stocker les critères de recherche appliqués lors du filtrage des prospects.
    /// </summary>
    public class FiltresProspects
    {
        

       

        /// <summary>
        /// Liste des sources filtrées pour rechercher les prospects associés à ces sources.
        /// </summary>
        private List<string> _sourcesFiltrees = new List<string>();

        /// <summary>
        /// Date de début pour filtrer les prospects en fonction de leur date d'importation.
        /// </summary>
        private DateTime? _dateDebut = null;

        /// <summary>
        /// Date de fin pour filtrer les prospects en fonction de leur date d'importation.
        /// </summary>
        private DateTime? _dateFin = null;

        /// <summary>
        /// Indicateur permettant de voir les prospects qui ne sont pas sur liste noire.
        /// Par défaut, il est `true` pour voir uniquement les prospects valides.
        /// </summary>
        private bool _voirSansListeNoire = true;

        /// <summary>
        /// Indicateur permettant de voir les prospects sur liste noire.
        /// Par défaut, il est `false` pour ne pas inclure les prospects blacklistés dans la recherche.
        /// </summary>
        private bool _voirListeNoire = false;

        

        /// <summary>
        /// Propriété pour accéder ou modifier la liste des sources à filtrer.
        /// </summary>
        public List<string> sourcesFiltrees
        {
            get { return new List<string>(_sourcesFiltrees); }
            set 
            {
                _sourcesFiltrees = new List<string>(value); // Assigner une copie de la liste 
            }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier la date de début de l'intervalle.
        /// Déclenche une vérification de cohérence des dates lors de la modification.
        /// </summary>
        public DateTime? dateDebut
        {
            get => _dateDebut;
            set
            {
                VerifierCohérenceDates();
                _dateDebut = value;
                
            }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier la date de fin de l'intervalle.
        /// Déclenche une vérification de cohérence des dates lors de la modification.
        /// </summary>
        public DateTime? dateFin
        {
            get => _dateFin;
            set
            {
                VerifierCohérenceDates();
                _dateFin = value;
                
            }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier l'indicateur de visualisation des prospects non blacklistés.
        /// </summary>
        public bool voirSansListeNoire
        {
            get => _voirSansListeNoire;
            set => _voirSansListeNoire = value;
        }

        /// <summary>
        /// Propriété pour accéder ou modifier l'indicateur de visualisation des prospects sur liste noire.
        /// </summary>
        public bool voirListeNoire
        {
            get => _voirListeNoire;
            set => _voirListeNoire = value;
        }

        /// <summary>
        /// Méthode privée pour vérifier la cohérence entre la date de début et la date de fin.
        /// Elle s'assure que la date de début n'est pas postérieure à la date de fin.
        /// </summary>
        private void VerifierCohérenceDates()
        {
            if (_dateDebut.HasValue && _dateFin.HasValue && _dateDebut > _dateFin)
            {
                throw new ArgumentException("La date de début ne peut pas être postérieure à la date de fin.");
            }
        }
    }
}
