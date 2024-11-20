using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Exceptions
{
    public class ExceptionNumTel : Exception
    {
        public ExceptionNumTel(string message) : base(message)
        {
        }
    }
}
