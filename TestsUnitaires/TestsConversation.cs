using Client.Model.Campagness;
using Client.Model.Conversationss;
using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;
using Xunit;

namespace TestsUnitaires
{
    public class TestsConversation
    {
        [Fact]
        public void TestConversation_Constructeur_ProprietesCorrectes()
        {
            // Arrange
            int id = 1;
            EtatConversation etat = EtatConversation.EnCours;
            List<Message> messages = new List<Message>();
            Question questionActuelle = new Question("Question test");
            Campagne campagne = new Campagne(1, "Campagne test", DateTime.Now);
            int idProspect = 1;

            // Act
            Conversation conversation = new Conversation(id, etat, messages, questionActuelle)
            {
                campagne = campagne,
                idProspect = idProspect
            };

            // Assert
            Assert.Equal(id, conversation.id);
            Assert.Equal(etat, conversation.etat);
            Assert.Equal(messages, conversation.messages);
            Assert.Equal(questionActuelle, conversation.questionActuelle);
            Assert.Equal(campagne, conversation.campagne);
            Assert.Equal(idProspect, conversation.idProspect);
        }

        [Fact]
        public void TestConversation_Proprietes_GettersEtSettersFonctionnent()
        {
            // Arrange
            Conversation conversation = new Conversation(1, EtatConversation.EnCours, new List<Message>(), new Question("Question test"));

            // Act
            conversation.etat = EtatConversation.Terminee;
            conversation.messages = new List<Message>() { new Message(1, "Message test", DateTime.Now, true) };
            conversation.questionActuelle = new Question("Nouvelle question");
            conversation.campagne = new Campagne(1, "Nouvelle campagne", DateTime.Now);

            // Assert
            Assert.Equal(EtatConversation.Terminee, conversation.etat);
            Assert.Single(conversation.messages);
            Assert.Equal("Nouvelle question", conversation.questionActuelle.message);
            Assert.Equal("Nouvelle campagne", conversation.campagne.nom);
        }
        [Fact]
        public void TestConversation_Messages_AjoutEtSuppression()
        {
            // Arrange
            Conversation conversation = new Conversation(1, EtatConversation.EnCours, new List<Message>(), new Question("Question test"));
            Message message1 = new Message(1, "Message 1", DateTime.Now, true);
            Message message2 = new Message(2, "Message 2", DateTime.Now, false);

            // Act
            conversation.messages.Add(message1);
            conversation.messages.Add(message2);
            conversation.messages.Remove(message1);

            // Assert
            Assert.Equal(1, conversation.messages.Count);
            Assert.Contains(message2, conversation.messages);
            Assert.DoesNotContain(message1, conversation.messages);
        }

        [Fact]
        public void TestConversation_QuestionActuelle_Modification()
        {
            // Arrange
            Conversation conversation = new Conversation(1, EtatConversation.EnCours, new List<Message>(), new Question("Question test"));
            Question nouvelleQuestion = new Question("Nouvelle question");

            // Act
            conversation.questionActuelle = nouvelleQuestion;

            // Assert
            Assert.Equal(nouvelleQuestion, conversation.questionActuelle);
            Assert.NotEqual("Question test", conversation.questionActuelle.message);
        }
    }
}