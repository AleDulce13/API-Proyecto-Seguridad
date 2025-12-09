namespace Api_Seguridad_Proyecto.Models
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; } // encriptada
    }
}
