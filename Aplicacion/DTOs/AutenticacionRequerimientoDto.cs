using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion.DTOs
{
    public class AutenticacionRequerimientoDto
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }
}
