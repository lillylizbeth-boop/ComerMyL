using Aplicacion.DTOs;
using Infraestructura.Modelos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Infraestructura.Servicios
{
    public class AutenticacionServicio
    {
        private readonly string _apiURL = "https://avantictech.net.pe/querydb.php";
        public HttpClient _httpCliente;

        public async Task<AutenticacionRespuestaDto> ValidarCredencialesAsync(
            AutenticacionRequerimientoDto requerimiento)
        {
            _httpCliente = new HttpClient();
            try
            {
                // Formar requerimiento
                var consulta = new ConsultaRequerida
                {
                    Resource = "usuarios",
                    Action = "read",
                    Fields = new List<string> { "id", "usuario", "password", "nombre_completo", "rol_id" },
                    Filters = new Dictionary<string, object>
                    {
                        { "usuario", requerimiento.NombreUsuario },
                        { "password", requerimiento.Clave }
                    }
                };

                // Construir el json para enviar
                var json = JsonSerializer.Serialize(consulta);

                // Generar contenido para enviar
                var contenido = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                // Enviar el contenido al servicio
                HttpResponseMessage respuesta = await _httpCliente.PostAsync(_apiURL, contenido);

                if (respuesta.IsSuccessStatusCode)
                {
                    var jsonRespuesta = await respuesta.Content.ReadAsStringAsync();
                    var autenticacionRespuesta = JsonSerializer.Deserialize<List<AutenticacionRespuestaDto>>(jsonRespuesta);
                    var usuario = autenticacionRespuesta?.FirstOrDefault();

                    if (usuario != null)
                    {
                        usuario.Autenticado = true;
                        return usuario;
                    }
                    else
                    {
                        return new AutenticacionRespuestaDto
                        {
                            Autenticado = false,
                            MensajeError = "Error en las credenciales de acceso."
                        };
                    }
                }
                else
                {
                    return new AutenticacionRespuestaDto
                    {
                        Autenticado = false,
                        MensajeError = "Error en la solicitud al servicio de autenticación."
                    };
                }
            }
            catch (HttpRequestException)
            {
                return new AutenticacionRespuestaDto
                {
                    Autenticado = false,
                    MensajeError = "Error de red al intentar autenticar al usuario."
                };
            }
            catch (Exception)
            {
                return new AutenticacionRespuestaDto
                {
                    Autenticado = false,
                    MensajeError = "Error al intentar autenticar al usuario."
                };
            }
        }
    }
}
