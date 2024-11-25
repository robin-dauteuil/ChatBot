using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Model.Scenarios
{
    public interface IScenarioDAO
    {
        public Task<IEnumerable<Scenario>> RecupererTousScenarios();

        public Task<bool> DeclencherCampagne(Campagne campagne);
    }
}
