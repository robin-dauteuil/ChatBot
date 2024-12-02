using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Client.VueModel
{
    /// <summary>
    /// Logique de base pour les classes implémentant <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public abstract class Notificateur : INotifyPropertyChanged
    {
        /// <summary>
        /// Évènement déclenché lorsqu'une propriété change.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Modifie la valeur d'une propriété et notifie les écouteurs.
        /// </summary>
        /// <typeparam name="T">Type de la propriété.</typeparam>
        /// <param name="stockage">Référence à une propriété en lecture/écriture.</param>
        /// <param name="valeur">Nouvelle valeur de la propriété.</param>
        /// <param name="nomPropriete">Nom de la propriété utilisé pour la notification. Facultatif et peut être obtenu automatiquement lorsque le compilateur
        /// supporte <see cref="CallerMemberNameAttribute"/>.</param>
        /// <returns>Vrai si la valeur a changé, faux sinon</returns>
        protected virtual bool Modifier<T>(T stockage, T valeur, [CallerMemberName] string nomPropriete = null)
        {
            if (object.Equals(stockage, valeur)) return false;
            stockage = valeur;
            // Log.DebugFormat("{0}.{1} = {2}", this.GetType().Name, nomPropriete, stockage);
            this.Notifier(nomPropriete);
            return true;
        }

        /// <summary>
        /// Notifie les écouteurs qu'une propriété a changé.
        /// </summary>
        /// <param name="nomPropriete">Nom de la propriété utilisé pour la notification. Facultatif et peut être obtenu automatiquement lorsque le compilateur
        /// supporte <see cref="CallerMemberNameAttribute"/>.</param>
        protected virtual void Notifier([CallerMemberName] string nomPropriete = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));
        }
    }
}
