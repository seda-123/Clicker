using System.Net.Http.Json;
using System.Text.Json;
using Clicker.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace Clicker.Services
{
    internal class UsuarioService
    {
        private readonly ApiService api;

        public UsuarioService()
        {
            api = new ApiService();
        }

        // Obtener todos los usuarios
        public async Task<List<Usuario>> ObtenerUsuariosAsync()
        {
            var usuarios = await api.Cliente
                .GetFromJsonAsync<List<Usuario>>("api/User");

            if (usuarios == null)
            {
                return new List<Usuario>();
            }

            foreach (var usuario in usuarios)
            {
                usuario.UserName = usuario.UserName.Trim();
                usuario.Rol = usuario.Rol.Trim();
            }

            return usuarios;
        }



        // Crear un nuevo alumno
        public async Task CrearUsuarioAsync(string username, string password)
        {
            var nuevoUsuario = new
            {
                user_name = username,
                password_hash = password
            };

            HttpResponseMessage respuesta = await api.Cliente
                .PostAsJsonAsync("api/User", nuevoUsuario);

            string contenido = await respuesta.Content.ReadAsStringAsync();

            if (!respuesta.IsSuccessStatusCode)
            {
                string mensaje = contenido;

                try
                {
                    using (JsonDocument documento = JsonDocument.Parse(contenido))
                    {
                        if (documento.RootElement.TryGetProperty(
                            "missatge", out JsonElement propiedad))
                        {
                            mensaje = propiedad.GetString();
                        }
                    }
                }
                catch (JsonException)
                {
                    // Conservamos el mensaje original
                }

                throw new HttpRequestException(
                    mensaje,
                    null,
                    respuesta.StatusCode
                );
            }
        }
    }
}
