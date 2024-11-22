using Client.ChatBotProj.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.ChatBotProj.VueModel
{
    internal class QuestionVM
    {
        private Question model;


        public QuestionVM(Question model)
        {
            this.model = model;
        }
    }
}
