using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Prospect
    {
        private int _idProspect;
        private string _nom;
        private string _prenom;
        private string _telephone;
        private DateTime _dateImport;
        private bool _estBloque;
        private Statut _statut;
        private List<string> _sources;

        public int idProspect { get => _idProspect; set => _idProspect = value; }
        public string nom { get => _nom; set => _nom = value; }
        public string prenom { get => _prenom; set => _prenom = value; }
        public string telephone { get => _telephone; set => _telephone = value; }
        public DateTime dateImport { get => _dateImport; set => _dateImport = value; }
        public bool estBloque { get => _estBloque; set => _estBloque = value; }
        public Statut statut { get => _statut; set => _statut = value; }
        public List<string> sources { get => _sources; set => _sources = value; }


    }
}
