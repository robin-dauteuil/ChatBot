using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.FiltreProspect
{
    public  class FiltresProspects
    {

        // Attributs privés
        private string _nom = string.Empty;
        private string _prenom = string.Empty;
        private List<string> _sourcesFiltrees = new List<string>();
        private DateTime? _dateDebut = null;
        private DateTime? _dateFin = null;
        private bool _voirSansListeNoire = true;
        private bool _voirListeNoire = false;

        // Propriété pour l'attribut `Nom`
        public string nom
        {
            get { return _nom; }
            set { _nom = value; }
        }

        // Propriété pour l'attribut `Prenom`
        public string prenom
        {
            get { return _prenom; }
            set { _prenom = value; }
        }

        // Propriété pour l'attribut `SourcesFiltrees`
        public List<string> sourcesFiltrees
        {
            get { return _sourcesFiltrees; }
            set { _sourcesFiltrees = value; }
        }

        public DateTime? dateDebut
        {
            get => _dateDebut;
            set
            {
                _dateDebut = value;
                VerifierCohérenceDates();
            }
        }

        public DateTime? dateFin
        {
            get => _dateFin;
            set
            {
                _dateFin = value;
                VerifierCohérenceDates();
            }
        }
        public bool voirSansListeNoire
        {
            get => _voirSansListeNoire;
            set => _voirSansListeNoire = value;
        }
        public bool voirListeNoire
        {
            get => _voirListeNoire;
            set => _voirListeNoire = value;
        }

        // Méthode pour vérifier la cohérence des dates
        private void VerifierCohérenceDates()
        {
            if (_dateDebut.HasValue && _dateFin.HasValue && _dateDebut > _dateFin)
            {
                throw new ArgumentException("La date de début ne peut pas être postérieure à la date de fin.");
            }
        }
    }
}
