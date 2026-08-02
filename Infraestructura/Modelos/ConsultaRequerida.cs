using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructura.Modelos
{
    public class ConsultaRequerida
    {
        public string Resource { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public List<string> Fields { get; set; } = new();
        public Dictionary<string, object> Filters { get; set; } = new();
    }
}
