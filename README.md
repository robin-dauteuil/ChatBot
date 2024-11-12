# ChatbotRCS - Gestionnaire de Prospects pour la Prospection Immobilière

Bienvenue dans ChatbotRCS, une application de gestion des prospects spécialisée dans la prospection immobilière. Cette application permet de gérer les prospects de manière efficace et organisée, en offrant des fonctionnalités avancées pour l'ajout, la modification, la suppression, et le filtrage des prospects.

## Fonctionnalités

### 1. Ajouter un Prospect

- **Ajout manuel** : L'utilisateur peut ajouter un prospect en remplissant un formulaire avec les informations pertinentes (nom, prénom, numéro de téléphone, etc.).
- **Importation via fichier CSV** : Les prospects peuvent être ajoutés en important un fichier CSV. Lors de l'importation, si un prospect avec le même numéro de téléphone existe déjà, la nouvelle source est ajoutée au prospect existant, sans créer de doublon.

### 2. Modifier un Prospect

- **Modification des informations** : Vous pouvez mettre à jour les informations d'un prospect, telles que son nom, son prénom, et son numéro de téléphone.
- **Ajouter une nouvelle source** : En cas de besoin, il est possible d'ajouter une nouvelle source à un prospect existant.

### 3. Supprimer un Prospect

- **Suppression définitive** : Un prospect peut être supprimé de la base de données de manière permanente.
- **Mise en liste noire (blacklist)** : Au lieu de supprimer définitivement un prospect, il est possible de le mettre sur une "blacklist". Dans ce cas, seules les informations critiques (comme le numéro de téléphone) sont conservées, tandis que les autres informations sont supprimées. Cela permet d'empêcher de futurs contacts avec le prospect tout en évitant de le réenregistrer accidentellement.

### 4. Filtrer les Prospects

- **Filtres disponibles** : Vous pouvez filtrer la liste des prospects selon plusieurs critères :
  - **Nom** : Filtrer par le nom ou prénom du prospect.
  - **Sources** : Filtrer en fonction de la ou des sources associées.
  - **Date d'importation** : Filtrer les prospects en fonction de la période pendant laquelle ils ont été importés.
  - **Blacklist** : Filtrer les prospects pour voir uniquement ceux qui sont blacklistés ou ceux qui ne le sont pas.

### 5. Afficher et Imprimer la Fiche d'un Prospect

- **Détails du Prospect** : En double-cliquant sur un prospect dans le menu principal, vous pouvez accéder à la fiche détaillée de ce prospect, qui inclut toutes les informations le concernant.
- **Impression** : Il est possible d'imprimer la fiche d'un prospect pour conserver une version papier des informations.

### 6. Menu Principal

- **Liste des prospects** : Le menu principal affiche une liste de tous les prospects disponibles. Chaque ligne présente les informations de base du prospect, et un double-clic permet d'ouvrir la fiche détaillée.

## Instructions d'Utilisation

1. **Ajouter un Prospect** : Pour ajouter un nouveau prospect, utilisez le bouton `Ajouter` sur le menu principal. Vous pouvez choisir d'ajouter manuellement ou d'importer un fichier CSV.
2. **Modifier un Prospect** : Sélectionnez un prospect et cliquez sur `Modifier`. Vous pouvez alors mettre à jour les informations ou ajouter une nouvelle source.
3. **Supprimer ou Blacklister un Prospect** : Sélectionnez un prospect dans la liste, puis choisissez de le supprimer ou de le mettre sur la liste noire.
4. **Filtrer les Prospects** : Cliquez sur `Filtrer` dans le menu principal et définissez vos critères de filtrage (nom, source, date d'import, etc.).
5. **Imprimer la Fiche** : Double-cliquez sur un prospect pour accéder à sa fiche, puis cliquez sur le bouton `Imprimer` pour générer une version imprimable.

## Technologies Utilisées

- **C# / WPF** : Interface utilisateur et gestion des interactions.
- **SQLite** : Base de données utilisée pour stocker les informations des prospects.
- **LINQ** : Utilisé pour les requêtes et le filtrage des prospects.

## Remarques Importantes

- **Blacklist** : Le blacklisting permet de conserver uniquement le numéro de téléphone tout en supprimant les autres informations afin d'éviter les futurs contacts accidentels.



Merci d'utiliser ChatbotRCS pour gérer vos prospects immobiliers de manière efficace !

