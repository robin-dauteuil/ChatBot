using Client.ChatBotProj.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarioss
{
    public interface IScenarioDAO
    {
        public Task<IEnumerable<Scenario>> RecupererTousScenarios();

        public Task AjouterScenario(Scenario scenario);

        public Task ModifierScenario(Scenario scenario);

        public Task<bool> DeclencherCampagne(CampagneDTO campagneDTO);
    }
}
