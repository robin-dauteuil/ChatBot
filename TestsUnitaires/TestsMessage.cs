using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Client.Model.Conversationss;

namespace TestsUnitaires
{
    public class TestsMessage
    {
        [Fact]
        public void TestMessage_Constructeur_ProprietesCorrectes()
        {
            // Arrange
            int id = 1;
            string contenu = "Contenu du message";
            DateTime date = DateTime.Now;
            bool envoyeParProspect = true;
            bool estImage = false;

            // Act
            Message message = new Message(id, contenu, date, envoyeParProspect, estImage);

            // Assert
            Assert.Equal(id, message.id);
            Assert.Equal(contenu, message.contenu);
            Assert.Equal(date, message.date);
            Assert.Equal(envoyeParProspect, message.envoyeParProspect);
            Assert.Equal(estImage, message.estImage);
        }

        [Fact]
        public void TestMessage_Contenu_Modification()
        {
            // Arrange
            Message message = new Message(1, "Contenu initial", DateTime.Now, true);

            // Act
            message.contenu = "Nouveau contenu";

            // Assert
            Assert.Equal("Nouveau contenu", message.contenu);
        }

        [Fact]
        public void TestMessage_Date_Modification()
        {
            // Arrange
            Message message = new Message(1, "Contenu du message", DateTime.Now, true);
            DateTime nouvelleDate = DateTime.Now.AddHours(1);

            // Act
            message.date = nouvelleDate;

            // Assert
            Assert.Equal(nouvelleDate, message.date);
        }

        [Fact]
        public void TestMessage_EnvoyeParProspect_Modification()
        {
            // Arrange
            Message message = new Message(1, "Contenu du message", DateTime.Now, true);

            // Act
            message.envoyeParProspect = false;

            // Assert
            Assert.False(message.envoyeParProspect);
        }

        [Fact]
        public void TestMessage_EstImage_Modification()
        {
            // Arrange
            Message message = new Message(1, "Contenu du message", DateTime.Now, true);

            // Act
            message.estImage = true;

            // Assert
            Assert.True(message.estImage);
        }

        [Fact]
        public void TestMessage_Contenu_ValeurNull_NeModifiePasLeContenu()
        {
            // Arrange
            Message message = new Message(1, "Contenu initial", DateTime.Now, true);

            // Act
            message.contenu = null;

            // Assert
            Assert.Equal("Contenu initial", message.contenu);
        }

        [Fact]
        public void TestMessage_Contenu_ValeurVide_NeModifiePasLeContenu()
        {
            // Arrange
            Message message = new Message(1, "Contenu initial", DateTime.Now, true);

            // Act
            message.contenu = "";

            // Assert
            Assert.Equal("Contenu initial", message.contenu);
        }
    }
}
