using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Navigation;

namespace Client.Model.Prospectss.FiltreProspect
{
    /// <summary>
    /// Classe qui centralise tous les filtres pour la recherche de prospects.
    /// Elle permet de stocker les critères de recherche appliqués lors du filtrage des prospects.
    /// </summary>
    public class FiltresProspects : INotifyPropertyChanged
    {
        private List<string> _sourcesFiltrees = new List<string>();
        private DateTime? _dateDebut = null;
        private DateTime? _dateFin = null;
        private bool _voirSansListeNoire = true;
        private bool _voirListeNoire = false;
        private List<Statut> _statutsFiltrees = new List<Statut>();


        public FiltresProspects()
        {

        }

        public event PropertyChangedEventHandler? PropertyChanged;



        // Méthode pour notifier les changements de propriété
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Propriété pour accéder ou modifier la liste des sources à filtrer.
        /// </summary>
        public List<string> sourcesFiltrees
        {
            get { return new List<string>(_sourcesFiltrees); }
            set
            {
                _sourcesFiltrees = new List<string>(value);
                OnPropertyChanged(nameof(sourcesFiltrees));
                OnPropertyChanged(nameof(NbFiltres)); // Met à jour NbFiltres
            }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier la date de début de l'intervalle.
        /// </summary>
        public DateTime? dateDebut
        {
            get => _dateDebut;
            set
            {
                if (_dateDebut != value)
                {
                    VerifierCohérenceDates(value, _dateFin); // Vérifie la cohérence avec la nouvelle valeur
                    _dateDebut = value;
                    OnPropertyChanged(nameof(dateDebut));
                    OnPropertyChanged(nameof(NbFiltres)); // Met à jour NbFiltres
                }
            }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier la date de fin de l'intervalle.
        /// </summary>
        public DateTime? dateFin
        {
            get => _dateFin;
            set
            {
                if (_dateFin != value)
                {
                    VerifierCohérenceDates(_dateDebut, value); // Vérifie la cohérence avec la nouvelle valeur
                    _dateFin = value;
                    OnPropertyChanged(nameof(dateFin));
                    OnPropertyChanged(nameof(NbFiltres)); // Met à jour NbFiltres
                }
            }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier l'indicateur de visualisation des prospects non blacklistés.
        /// </summary>
        public bool voirSansListeNoire
        {
            get => _voirSansListeNoire;
            set
            {

                if (_voirSansListeNoire != value)
                {
                    _voirSansListeNoire = value;
                    OnPropertyChanged(nameof(voirSansListeNoire));
                    OnPropertyChanged(nameof(NbFiltres)); // Met à jour NbFiltres
                }
            }
        }

        /// <summary>
        /// Propriété pour accéder ou modifier l'indicateur de visualisation des prospects sur liste noire.
        /// </summary>
        public bool voirListeNoire
        {
            get => _voirListeNoire;
            set
            {

                if (_voirListeNoire != value)
                {
                    _voirListeNoire = value;
                    OnPropertyChanged(nameof(voirListeNoire));
                    OnPropertyChanged(nameof(NbFiltres)); // Met à jour NbFiltres
                }
            }
        }

        /// <summary>
        /// Propriété calculée pour le nombre de filtres actifs.
        /// </summary>
        public int NbFiltres
        {
            get
            {
                int count = 0;
                if (_sourcesFiltrees.Count > 0) count = count + _sourcesFiltrees.Count();
                if (_dateDebut.HasValue) count++;
                if (_dateFin.HasValue) count++;

                // Compter les statuts sélectionnés
                if (_statutsFiltrees.Count > 0) count = count + _statutsFiltrees.Count();

                return count;
            }
        }



        /// <summary>
        /// liste des statuts utilisés pour filtrer les prospects.
        /// </summary>
        public List<Statut> StatutsFiltrees
        {
            get{ return new List<Statut>(_statutsFiltrees); } 
            set
            {
                _statutsFiltrees = new List<Statut>(value ?? Enumerable.Empty<Statut>());
                OnPropertyChanged(nameof(StatutsFiltrees));
                OnPropertyChanged(nameof(NbFiltres));
            }
        }

        /// <summary>
        /// Méthode privée pour vérifier la cohérence entre deux dates.
        /// </summary>
        /// <param name="dateDebut">La date de début proposée.</param>
        /// <param name="dateFin">La date de fin proposée.</param>
        /// <exception cref="ArgumentException">Levée si la cohérence des dates est invalide.</exception>
        private void VerifierCohérenceDates(DateTime? dateDebut, DateTime? dateFin)
        {
            if (dateDebut.HasValue && dateFin.HasValue && dateDebut > dateFin)
            {
                throw new ArgumentException("La date de début ne peut pas être postérieure à la date de fin.");
            }
        }



    }
}
