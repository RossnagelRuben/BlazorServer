
using BlazorServer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
namespace BlazorServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly string connectionString = "Server=tcp:sql1003.site4now.net,1433;Initial Catalog=db_aba260_server;User ID=db_aba260_server_admin;Password=Rubencito1998...;Encrypt=True;TrustServerCertificate=True;";

        [HttpPost]
        public async Task<IActionResult> RegistrarUsuario([FromBody] Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Correo_Usuario) || string.IsNullOrWhiteSpace(usuario.Pass_Usuario))
                return BadRequest("Correo y contraseña son requeridos.");

            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                var query = "INSERT INTO Usuarios (Correo_Usuario, Pass_Usuario) VALUES (@Correo, @Pass)";
                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Correo", usuario.Correo_Usuario);
                command.Parameters.AddWithValue("@Pass", usuario.Pass_Usuario);

                await command.ExecuteNonQueryAsync();

                return Ok("Usuario registrado correctamente");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error en el servidor: " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult Test()
        {
            return Ok("API funcionando");
        }


        [HttpGet("todos")]
        public async Task<ActionResult<List<Usuario>>> ObtenerUsuarios()
        {
            var usuarios = new List<Usuario>();

            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                var query = "SELECT Correo_Usuario, Pass_Usuario FROM Usuarios";
                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    usuarios.Add(new Usuario
                    {
                        Correo_Usuario = reader["Correo_Usuario"].ToString(),
                        Pass_Usuario = reader["Pass_Usuario"].ToString()
                    });
                }

                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error al obtener los usuarios: " + ex.Message);
            }
        }


    }
}
