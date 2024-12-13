using Client.Model.Scenarioss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.VueModel.Conversationss
{
    public class QuestionVM
    {
        private Question model;


        public QuestionVM(Question model)
        {
            this.model = model;
        }

        public override string ToString()
        {
            return model.message;
        }
    }
}
