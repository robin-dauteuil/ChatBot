using Client.Model;
using Client.Reseau;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.VueModel
{
    public class ProspectsVM : INotifyPropertyChanged
    {

        private Prospects _model;

        private List<ProspectVM> _listeProspects = new List<ProspectVM>();

        private IProspectDAO _prospectDAO = new ProspectDAO();

        public IEnumerable<ProspectVM> listeProspects
        {
            get
            {
                return _listeProspects;
            }
        }


        public ProspectsVM(Prospects model) 
        {
            this._model = model;
            this._model.PropertyChanged += Model_PropertyChanged;

        }

        private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "listeProspects")
            {
                UpdateListeProspects();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void Notifier(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

Ster2Lune
En direct
Ster2Lune
 
 
Ster2Lune
 
Lucas Lefaure
 
Robin78
Equipe Innova
 
Écran de Ster2Lune
 
 
1080p
30 FPS
En direct
Discussion de Equipe Innova
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
 — 
﻿
pour sélectionner
        }

        #region --------------- Methodes ---------------
        /// <summary>
        /// Met à jour la liste visuelle des utilisateurs
        /// </summary>
        private void UpdateListeProspects()
        {
            _listeProspects.Clear();
            foreach (Prospect prospect in _model.listeProspects)
            {
                _listeProspects.Add(new ProspectVM(prospect));
            }
            Notifier("listeProspects");
        }


        /// <summary>
        /// Supprime un invité à l'aide du DAO
        /// </summary>
        /// <param name="inviteVM">invité à supprimer</param>
        public async void SupprimerProspect(ProspectVM prospectVM)
        {
            await _prospectDAO.SupprimerProspect(prospectVM.model);
            //model.SetInvites(await new ProspectDAO().GetAllInvites());
        }


        public void FiltrerProspect(string nom = "", string prenom = "", List<string> sourcesFiltrees = null) 
        {
            FiltreurProspect filtreur = new FiltreurProspect();

            List<ProspectVM> listeFilter = filtreur.Filtrer(this._listeProspects, nom, prenom, sourcesFiltrees);
            List<Prospect> prospectsFiltres = listeFilter.Select(vm => vm.model).ToList();
            _model.SetProspects(prospectsFiltres);
        }

        #endregion
    }
}
