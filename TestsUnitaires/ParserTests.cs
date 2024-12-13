using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serveur.ChatBotProj;
using Serveur.Services;

namespace TestsUnitaires
{
    public class ParserTests
    {

        private readonly Parser _parser;

        public ParserTests()
        {
            _parser = new Parser();
        }

        [Fact]
        public void ParseReponse_ShouldTrimWhitespaceAndUppercase()
        {
            // Arrange
            string input = "   hello world   ";
            string expected = "HELLO WORLD";

            // Act
            string result = _parser.ParseReponse(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ParseReponse_ShouldHandleEmptyString()
        {
            // Arrange
            string input = "";
            string expected = ""; // La chaîne normalisée d'une chaîne vide doit être vide

            // Act
            string result = _parser.ParseReponse(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ParseReponse_ShouldHandleSpecialCharacters()
        {
            // Arrange
            string input = " !@#Hello$%^ ";
            string expected = "!@#HELLO$%^";

            // Act
            string result = _parser.ParseReponse(input);

            // Assert
            Assert.Equal(expected, result);
        }

       
        [Fact]
        public void ParseReponse_ShouldHandleAlreadyNormalizedInput()
        {
            // Arrange
            string input = "HELLO WORLD";
            string expected = "HELLO WORLD";

            // Act
            string result = _parser.ParseReponse(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ParseReponse_ShouldNormalizeMixedCaseInput()
        {
            // Arrange
            string input = "HeLLo WoRLd";
            string expected = "HELLO WORLD";

            // Act
            string result = _parser.ParseReponse(input);

            // Assert
            Assert.Equal(expected, result);
        }

        
    }
}
