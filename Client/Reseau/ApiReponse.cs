using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Reseau
{
    public class ApiReponse
    {
        public int Success { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
    }
}
