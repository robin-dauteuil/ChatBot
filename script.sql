-- Suppression des tables si elles existent
DROP TABLE IF EXISTS prospects;
DROP TABLE IF EXISTS provenir;
DROP TABLE IF EXISTS sources;
DROP TABLE IF EXISTS Scenarios_Chatbot;
DROP TABLE IF EXISTS Questions;
DROP TABLE IF EXISTS Campagnes;
DROP TABLE IF EXISTS Conversations;
DROP TABLE IF EXISTS Messages;
DROP TABLE IF EXISTS Suivre;

-- Table prospects
CREATE TABLE prospects (
  idProspect INTEGER PRIMARY KEY AUTOINCREMENT,
  nom TEXT,
  prenom TEXT,
  telephone TEXT UNIQUE,
  dateImport TEXT,
  adresse TEXT,
  codePostal INTEGER,
  mail TEXT,
  idStatus INTEGER
);

-- Table sources
CREATE TABLE sources (
  idSource INTEGER PRIMARY KEY AUTOINCREMENT,
  Nom TEXT UNIQUE
);

-- Table provenir
CREATE TABLE provenir (
  idProspect INTEGER,
  idSource INTEGER,
  PRIMARY KEY (idProspect, idSource),
  FOREIGN KEY (idProspect) REFERENCES prospects (idProspect) ON DELETE CASCADE,
  FOREIGN KEY (idSource) REFERENCES sources (idSource) ON DELETE CASCADE
);

-- Table Scenarios_Chatbot
CREATE TABLE Scenarios_Chatbot (
  idScenario INTEGER PRIMARY KEY AUTOINCREMENT,
  nom TEXT
);

-- Table Questions
CREATE TABLE Questions (
  idQuestion INTEGER PRIMARY KEY AUTOINCREMENT,
  intitule TEXT,
  image TEXT,
  idScenario INTEGER,
  FOREIGN KEY (idScenario) REFERENCES Scenarios_Chatbot (idScenario)
);

-- Table Campagnes
CREATE TABLE Campagnes (
  idCampagne INTEGER PRIMARY KEY AUTOINCREMENT,
  nom TEXT,
  dateCampagne TEXT,
  idScenario INTEGER,
  FOREIGN KEY (idScenario) REFERENCES Scenarios_Chatbot (idScenario)
);

-- Table Conversations
CREATE TABLE Conversations (
  idConversation INTEGER PRIMARY KEY AUTOINCREMENT,
  idProspect INTEGER,
  idQuestion INTEGER,
  idEtat INTEGER,
  idCampagne INTEGER,
  FOREIGN KEY (idProspect) REFERENCES prospects (idProspect),
  FOREIGN KEY (idQuestion) REFERENCES Questions (idQuestion),
  FOREIGN KEY (idCampagne) REFERENCES Campagnes (idCampagne)
);

-- Table Messages
CREATE TABLE Messages (
  idMessage INTEGER PRIMARY KEY AUTOINCREMENT,
  message TEXT,
  dateMessage TEXT,
  estProspect BOOLEAN,
  estImage BOOLEAN,
  idConversation INTEGER,
  FOREIGN KEY (idConversation) REFERENCES Conversations (idConversation)
);

-- Table Suivre
CREATE TABLE Suivre (
  idQuestion INTEGER,
  reponse TEXT,
  idSuivant INTEGER,
  PRIMARY KEY (idQuestion),
  FOREIGN KEY (idQuestion) REFERENCES Questions (idQuestion),
  FOREIGN KEY (idSuivant) REFERENCES Questions (idQuestion)
);
