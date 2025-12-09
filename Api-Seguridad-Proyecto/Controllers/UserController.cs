using Api_Seguridad_Proyecto.Models;
using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using static Google.Apis.Requests.BatchRequest;


namespace Api_Seguridad_Proyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly HttpClient _http;
        private const string firebaseUrl = "https://proyecto-seguridad-f6fcf-default-rtdb.firebaseio.com/";

        public UserController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient();
        }

        // ------------------ REGISTRAR ------------------
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] Usuario usuario)
        {
            string url = "https://proyecto-seguridad-f6fcf-default-rtdb.firebaseio.com/Users.json";

            usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(usuario.Contraseña);

            string json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                return BadRequest("Error al registrar");

            string result = await response.Content.ReadAsStringAsync();

            return Ok(new { message = "Usuario registrado", firebaseId = result });
        }

        // ------------------ LOGIN ------------------
        [HttpPost("login")]

        public async Task<IActionResult> Login([FromQuery] string email, [FromQuery] string password)
        {
            var response = await _http.GetStringAsync($"{firebaseUrl}Users.json");

            if (response == "null")
                return BadRequest("No hay usuarios");

            var usuarios = JsonConvert.DeserializeObject<Dictionary<string, Usuario>>(response);

            var user = usuarios.Values.FirstOrDefault(x => x.Correo == email);

            if (user == null)
                return BadRequest("Email no existe");

            bool correcto = BCrypt.Net.BCrypt.Verify(password, user.Contraseña);

            if (!correcto)
                return BadRequest("Contraseña incorrecta");

            return Ok("Inicio de sesión correcto");
        }

        // ------------------ OBTENER TODOS ------------------
        [HttpGet("lista")]
        public async Task<IActionResult> GetUsuarios()
        {
            // Usar HttpClient inyectado
            var response = await _http.GetAsync($"{firebaseUrl}Users.json");

            if (!response.IsSuccessStatusCode)
                return BadRequest("Error al obtener los usuarios");

            var json = await response.Content.ReadAsStringAsync();

            if (json == "null")
                return Ok(new { message = "No hay usuarios registrados" });

            // Deserializar
            var usuarios = JsonConvert.DeserializeObject<Dictionary<string, Usuario>>(json);

            return Ok(usuarios);
        }

        [HttpPut("actualizar/{id}")]
        public async Task<IActionResult> Actualizar(string id, [FromBody] Usuario usuario)
        {
            // Si el usuario envió una contraseña nueva, la encriptamos
            if (!string.IsNullOrEmpty(usuario.Contraseña))
            {
                usuario.Contraseña = BCrypt.Net.BCrypt.HashPassword(usuario.Contraseña);
            }

            // Serializar el usuario completo
            string json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // IMPORTANTE: usa el nombre CORRECTO de tu nodo (usuarios / Users / etc.)
            var response = await _http.PutAsync($"{firebaseUrl}Users/{id}.json", content);

            if (response.IsSuccessStatusCode)
                return Ok("Usuario actualizado correctamente");

            return BadRequest("Error al actualizar");
        }


        // ------------------ ELIMINAR ------------------
        [HttpDelete("eliminar/{id}")]
        public async Task<IActionResult> Eliminar(string id)
        {

            var response = await _http.DeleteAsync($"{firebaseUrl}Users/{id}.json");

            if (response.IsSuccessStatusCode)
                return Ok("Usuario Eliminado");

            return BadRequest("Error al eliminar, ID o ruta incorrecta");
        }
    }
}

