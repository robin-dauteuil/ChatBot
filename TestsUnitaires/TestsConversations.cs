using Client.Model.Conversationss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Client.Model.Scenarioss;

namespace TestsUnitaires
{
    public class TestsConversations
    {
        [Fact]
        public void TestConversations_Constructeur_ListeVide()
        {
            // Act
            Conversations conversations = new Conversations();

            // Assert
            Assert.Empty(conversations.listConversations);
        }

        [Fact]
        public void TestConversations_AjouterConversation_AjouteConversationALaListe()
        {
            // Arrange
            Conversations conversations = new Conversations();
            Conversation conversation = new Conversation(1, EtatConversation.EnCours, new List<Message>(), new Question("Question test"));

            // Act
            conversations.AjouterConversation(conversation);

            // Assert
            Assert.Contains(conversation, conversations.listConversations);
        }

        [Fact]
        public void TestConversations_SetConversations_RemplaceListeConversations()
        {
            // Arrange
            Conversations conversations = new Conversations();
            List<Conversation> nouvelleListe = new List<Conversation>()
            {
                new Conversation(1, EtatConversation.EnCours, new List<Message>(), new Question("Question test")),
                new Conversation(2, EtatConversation.Terminee, new List<Message>(), new Question("Question test 2"))
            };

            // Act
            conversations.SetConversations(nouvelleListe);

            // Assert
            Assert.Equal(nouvelleListe, conversations.listConversations);
        }

        [Fact]
        public void TestConversations_SetConversations_ListeNull_ListeVide()
        {
            // Arrange
            Conversations conversations = new Conversations();

            // Act
            conversations.SetConversations(null);

            // Assert
            Assert.Empty(conversations.listConversations);
        }

        [Fact]
        public void TestConversations_AjouterConversation_PlusieursConversations()
        {
            // Arrange
            Conversations conversations = new Conversations();
            Conversation conversation1 = new Conversation(1, EtatConversation.EnCours, new List<Message>(), new Question("Question test 1"));
            Conversation conversation2 = new Conversation(2, EtatConversation.Terminee, new List<Message>(), new Question("Question test 2"));

            // Act
            conversations.AjouterConversation(conversation1);
            conversations.AjouterConversation(conversation2);

            // Assert
            Assert.Equal(2, conversations.listConversations.Count);
            Assert.Contains(conversation1, conversations.listConversations);
            Assert.Contains(conversation2, conversations.listConversations);
        }
    }
}
