using Client.ChatBotProj.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.VueModel
{
    internal class ScenarioVM
    {

        public string Nom
        {
            get { return model.nom; }
        }

        public Scenario Model { get => model;  }

        private Scenario model;

        public ScenarioVM(Scenario model)
        {
            this.model = model;
        }
    }
}
