// Initialiser le scénario
using ChatBot;
using Model;



Prospect prospect1 = new Prospect { prenom = "Jean" };

List<Prospect> prospects = new List<Prospect> { prospect1 };




ChatBotManager.Instance.InitierConversation(ChatBotManager.Scenario, prospects);