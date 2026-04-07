using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartStepApp.Models
{
    public class Alerta
    {
        public string Titulo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string ColorHex { get; set; } = string.Empty;
    }
}
