# ChatbotRCS - Gestionnaire de Prospection Immobilière et de Campagnes Automatisées

Bienvenue dans **ChatbotRCS**, une solution complète pour la gestion des prospects et la prospection immobilière. Avec une interface intuitive et des outils puissants, ChatbotRCS facilite la gestion des prospects, la création de scénarios dynamiques, et le lancement de campagnes de démarchage automatisées. Vous pouvez également suivre les conversations en cours et gérer les réponses des prospects de manière centralisée.

---

## **Fonctionnalités**

### **1. Gestion Avancée des Prospects**
#### **Ajout d'un Prospect**
- **Ajout manuel** : Ajoutez un prospect en remplissant un formulaire comprenant les informations essentielles (nom, prénom, numéro de téléphone, etc.).
- **Importation via fichier CSV** : Importez des prospects à partir de fichiers CSV. Si un prospect avec le même numéro de téléphone existe déjà, la nouvelle source est ajoutée sans créer de doublons.

#### **Modification des Prospects**
- **Mise à jour des informations** : Modifiez les informations d'un prospect existant, telles que son nom, prénom ou numéro de téléphone.
- **Ajout de sources supplémentaires** : Enrichissez un prospect existant en lui associant de nouvelles sources.

#### **Suppression et Blacklist**
- **Suppression définitive** : Supprimez complètement un prospect de la base de données.
- **Mise en liste noire (blacklist)** : Conformément à la RGPD, placez un prospect sur liste noire. Seul son numéro de téléphone est conservé, et toutes les autres informations sont supprimées pour empêcher tout futur contact accidentel.

#### **Filtrage des Prospects**
- **Critères de filtrage disponibles** :
  - Par nom ou prénom.
  - Par source associée.
  - Par date d'importation (intervalle de dates).
  - **Par statut** : Filtrer les prospects par leur statut actuel, comme **Non Contacté**, **En Cours**, **Accepté**, **Refusé**, ou **Liste Noire**.

#### **Affichage et Impression de la Fiche d'un Prospect**
- **Détails complets** : Consultez une fiche détaillée pour chaque prospect en double-cliquant sur son entrée dans la liste.
- **Conversations associées** : Accédez directement aux conversations associées à un prospect depuis sa fiche.
- **Impression** : Générez une version imprimable de la fiche pour une utilisation hors ligne.

---

### **2. Gestion des Conversations**
- **Dernières réponses en page d'accueil** : Visualisez rapidement les réponses les plus récentes des prospects pour garder un œil sur les interactions en cours.
- **Conversations des prospects** :
  - Depuis la fiche d'un prospect : Consultez l'historique des échanges spécifiques à ce prospect.
  - Dans une page dédiée : Affichez toutes les conversations regroupées dans une interface centralisée.

---

### **3. Création de Scénarios Dynamiques**
- Créez des scénarios de démarchage sous forme d'arbre dynamique.
- Ajoutez des questions personnalisées avec plusieurs réponses possibles.
- Définissez des transitions entre les questions pour guider automatiquement les prospects dans leur parcours.

---

### **4. Lancement de Campagnes de Démarchage**
- **Sélection des prospects** : Choisissez les prospects à cibler dans votre liste.
- **Choix du scénario** : Associez un scénario à votre campagne.
- **Envoi automatisé d'emails** : Envoyez des emails personnalisés à chaque prospect en utilisant **MailKit**.
- **Gestion des réponses** :
  - Les réponses des prospects sont récupérées automatiquement via leur email.
  - Le scénario est mis à jour en fonction des réponses pour offrir une expérience interactive et guidée.

---

### **5. Conformité RGPD**
- **Chiffrement des données sensibles** :
  - Les données des prospects blacklistés sont chiffrées pour garantir leur confidentialité.
  - Utilisation d'algorithmes de chiffrement avancés pour respecter les normes de la RGPD.
- **Suppression des informations non essentielles** : Seules les informations critiques (comme le numéro de téléphone) sont conservées pour éviter les doublons accidentels.

---

## **Instructions d'Utilisation**

### **1. Gestion des Prospects**
- **Ajouter un prospect** : Cliquez sur le bouton "Ajouter" pour créer un prospect ou importer un fichier CSV.
- **Modifier un prospect** : Sélectionnez un prospect dans la liste et cliquez sur "Modifier".
- **Supprimer ou blacklister un prospect** : Sélectionnez un prospect, puis choisissez l'option appropriée.
- **Filtrer les prospects** : Utilisez les filtres disponibles pour afficher uniquement les prospects pertinents.

### **2. Gestion des Conversations**
- **Accéder aux conversations récentes** : Consultez la page d'accueil pour visualiser les réponses les plus récentes.
- **Consulter une conversation spécifique** :
  - Depuis la fiche d'un prospect.
  - Depuis la page dédiée aux conversations pour afficher toutes les interactions en cours.

### **3. Création de Scénarios**
- Accédez à l'interface de création de scénarios.
- Ajoutez des questions et définissez des réponses avec leurs transitions associées.

### **4. Lancer une Campagne**
- Sélectionnez les prospects à cibler.
- Associez un scénario et définissez un nom pour la campagne.
- Lancez la campagne pour envoyer des emails automatisés.

---

## **Technologies Utilisées**

- **C# / WPF** : Interface utilisateur et gestion des interactions.
- **ASP.NET** : API pour la communication client-serveur.
- **MailKit** : Envoi et réception d'emails via SMTP et IMAP.
- **SQLite** : Base de données pour le stockage des données des prospects et des campagnes.
- **LINQ** : Pour les requêtes et le filtrage des prospects.
- **Algorithmes de chiffrement** : SHA256, Implémentation conforme à la RGPD pour les données sensibles.


---

Merci d'utiliser **ChatbotRCS** pour optimiser votre gestion de prospects et vos campagnes de démarchage immobilier ! 🎯
