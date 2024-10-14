DROP SCHEMA chatbotRCS;
CREATE SCHEMA chatbotRCS;
USE chatbotRCS;

CREATE TABLE Sources(
   idSource INT auto_increment,
   Nom VARCHAR(50),
   PRIMARY KEY(idSource),
   UNIQUE(Nom)  -- Empêche l'insertion de sources avec des noms dupliqués
);

CREATE TABLE Prospects(
   idProspect INT auto_increment,
   nom VARCHAR(50),
   prenom VARCHAR(50),
   telephone VARCHAR(50),
   dateImport VARCHAR(50),
   isBlacklisted BOOLEAN,
   idStatus INT,
   PRIMARY KEY(idProspect),
   UNIQUE(telephone)  -- Empêche l'insertion de prospects avec des téléphones dupliqués
);

CREATE TABLE Provenir(
   idProspect INT,
   idSource INT,
   PRIMARY KEY(idProspect, idSource),
   FOREIGN KEY(idProspect) REFERENCES Prospects(idProspect) ON DELETE CASCADE,
   FOREIGN KEY(idSource) REFERENCES Sources(idSource) ON DELETE CASCADE
);