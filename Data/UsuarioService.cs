using System.Data.SqlClient;
using BlazorServer.Models;

namespace BlazorServer.Data
{
    public class UsuarioService
    {
        private readonly HttpClient _http;

        public UsuarioService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> RegistrarUsuario(Usuario usuario)
        {
            var response = await _http.PostAsJsonAsync("https://aspnetcore2025-001-site1.ltempurl.com/api/usuarios", usuario);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Usuario>> ObtenerUsuarios()
        {
            var response = await _http.GetFromJsonAsync<List<Usuario>>("https://aspnetcore2025-001-site1.ltempurl.com/api/usuarios/todos");
            return response ?? new List<Usuario>();
        }

    }
}
