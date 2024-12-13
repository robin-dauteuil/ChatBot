# ChatbotRCS - Gestionnaire de Prospection Immobilière et de Campagnes Automatisées

Bienvenue dans **ChatbotRCS**, une solution complète pour la gestion des prospects et la prospection immobilière. Avec une interface intuitive et des outils puissants, ChatbotRCS facilite la gestion des prospects, la création de scénarios dynamiques, et le lancement de campagnes de démarchage automatisées. Vous pouvez également suivre les conversations en cours et gérer les réponses des prospects de manière centralisée.

---

## **Justification architecture**
### **1. architecture client/serveur**
L'architecture client/serveur a été choisie pour garantir que le chatbot puisse fonctionner en permanence, indépendamment de l'état ou de la disponibilité des applications clientes. Cette configuration permet d'héberger le chatbot sur un serveur accessible 24/7, assurant ainsi une disponibilité continue pour répondre aux prospects à tout moment.

### **2. MVVM**
L’utilisation du pattern MVVM dans le client a été choisie pour structurer le code de manière modulaire et maintenable. Ce pattern permet de séparer efficacement la logique métier, l'interface utilisateur, et la gestion des données. Les ViewModels jouent un rôle central en représentant les modèles sous une forme adaptée à la vue, offrant ainsi une abstraction des données spécifiques à chaque composant visuel pour simplifier le data binding. De plus, des ViewModels dédiés aux collections d’objets centralisent les appels aux DAO, ce qui simplifie la gestion d’un ensemble d’objets en regroupant les opérations liées à leur cycle de vie, comme la récupération, la modification ou la suppression. Chaque collection d’objets est ainsi associée à son ViewModel, qui agit comme un point de coordination entre la vue et les modèles correspondants.

### **3. DAOs côté client**
L’utilisation de DAO côté client, accompagnés de leurs interfaces dédiées, a été choisie pour structurer l'accès aux données de manière claire et flexible. Les DAO permettent d'encapsuler les opérations liées à l'accès données, tout en masquant les détails d'implémentation spécifiques. Les interfaces dédiées définissent les fonctionnalités pour chaque DAO, ce qui facilite le remplacement ou la substitution des implémentations. Cette organisation améliore la modularité et permet une meilleure séparation des responsabilités en isolant la logique métier des détails d'accès aux données.

### **4. Manager côté serveur**
L’utilisation de managers côté serveur a été adoptée pour centraliser la gestion des actions et orchestrer les interactions entre les contrôleurs et la couche d’accès aux données. Les contrôleurs appellent les managers, qui sont responsables de la logique métier et des opérations impliquant les DAO ou autres services. Cette architecture permet de séparer les préoccupations : les contrôleurs se concentrent sur la gestion des requêtes, tandis que les managers assurent la coordination des opérations et l’enchaînement logique des actions. Les managers servent également de couche intermédiaire pour normaliser les appels aux DAO, garantissant une cohérence dans la manipulation des données et facilitant l’évolution du code.


### **5. Utilisation d'un Adapteur pour les services de messagerie**
L’utilisation d’un adaptateur pour gérer l’envoi et la réception de messages, combinée à une interface dédiée pour les adaptateurs, permet d’ajouter une couche d’abstraction flexible dans la gestion des communications. Cette interface standardise les méthodes d’envoi et de réception, garantissant une structure uniforme dans les interactions avec les services de messagerie. L’adaptateur sert de pont entre le manager du chatbot et le service de messagerie, en encapsulant les détails spécifiques d'implémentation, qu’il s’agisse d’e-mails, de SMS ou d'autres canaux de communication. En respectant le contrat défini par l’interface, l’adaptateur assure une indépendance entre les différentes couches du système.

L’adaptateur de messagerie (MailAdapter) repose sur un service de messagerie basé sur une classe abstraite ServiceMailBase, qui définit les comportements essentiels de la messagerie, comme l'envoi et la gestion des messages. Cette abstraction est implémentée par une classe concrète ServiceMail, qui prend en charge les spécificités techniques liées à l’envoi d’e-mails. Grâce à cette architecture, il devient possible de changer de service de mail en créant de nouvelles implémentations de ServiceMailBase, tout en préservant l’intégrité du système existant.

### **6. DAO côté serveur**
L’utilisation de DAO côté serveur avec une interface permet de standardiser l’accès aux données, tout en garantissant une modularité et une flexibilité. Chaque DAO implémente une interface dédiée, définissant les méthodes nécessaires pour interagir avec les entités spécifiques (comme les prospects, les scénarios, ou les messages). Ces DAO possèdent un attribut IBDDConnector, une interface qui standardise la création de commandes SQL et encapsule les détails spécifiques à la base de données sous-jacente. Grâce à cette abstraction, il devient possible de changer de technologie SQL en remplaçant simplement l’implémentation de IBDDConnector, sans modifier le code des DAO.

### **7. Utilisation d'un Automate pour le chatbot**
L’utilisation d’un automate pour gérer les scénarios du chatbot permet de modéliser les interactions en représentant les différentes questions comme des états et les réponses des prospects comme des transitions. Chaque état correspond à une question spécifique du scénario, tandis que les transitions déterminent le chemin à suivre en fonction des réponses fournies par le prospect.Cette approche rend le chatbot dynamique et facilement configurable, car les scénarios peuvent être créés ou modifiés en ajoutant de nouveaux états et transitions, sans altérer le code existant.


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
- **HandyControl** : Librairie utilisée pour enrichir l’expérience utilisateur avec des contrôles personnalisés et une interface utilisateur moderne


---

Merci d'utiliser **ChatbotRCS** pour optimiser votre gestion de prospects et vos campagnes de démarchage immobilier ! 🎯
