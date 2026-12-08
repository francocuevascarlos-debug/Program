using Newtonsoft.Json;

namespace BookingHotel.Models
{
    // Nodo "usuario". La clave del nodo es el UID de Firebase Authentication.
    public class Usuario
    {
        [JsonProperty("idusuario")] public long IdUsuario { get; set; }
        [JsonProperty("usuario")] public string NombreUsuario { get; set; }
        [JsonProperty("nombres")] public string Nombres { get; set; }
        [JsonProperty("apellidos")] public string Apellidos { get; set; }
        [JsonProperty("correo")] public string Correo { get; set; }
        // Nunca la contraseña real: solo un hash (la autenticación la maneja Firebase Auth)
        [JsonProperty("clave")] public string Clave { get; set; }
        [JsonProperty("is_active")] public bool IsActive { get; set; } = true;
        [JsonProperty("is_admin")] public bool IsAdmin { get; set; }
        [JsonProperty("fechacreacion")] public string FechaCreacion { get; set; }

        [JsonIgnore] public string Uid { get; set; }   // se asigna al leer (es la clave del nodo)
        [JsonIgnore] public string NombreCompleto => (Nombres + " " + Apellidos).Trim();

        // Solo para mostrar (no se guardan en Firebase)
        [JsonIgnore] public string Rol => IsAdmin ? "Administrador" : "Cliente";
        [JsonIgnore] public string Estado => IsActive ? "Activo" : "Inactivo";
    }
}
