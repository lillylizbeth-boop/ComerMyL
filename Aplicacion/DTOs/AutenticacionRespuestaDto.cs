using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aplicacion.DTOs
{
    public class AutenticacionRespuestaDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("usuario")]
        public string? Usuario { get; set; }

        [JsonPropertyName("nombre_completo")]
        public string? NombreCompleto { get; set; }

        [JsonPropertyName("rol_id")]
        public string? RolId { get; set; }

        // Propiedades de control interno
        public bool Autenticado { get; set; }
        public string? MensajeError { get; set; }
    }
}
