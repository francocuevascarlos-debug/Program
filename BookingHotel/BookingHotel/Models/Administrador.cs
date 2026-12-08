using Newtonsoft.Json;

namespace BookingHotel.Models
{
    // Nodo "administrador"
    public class Administrador
    {
        [JsonProperty("administrador_id")] public long AdministradorId { get; set; }
        [JsonProperty("nombre")] public string Nombre { get; set; }
        [JsonProperty("is_active")] public bool IsActive { get; set; } = true;

        // Solo para mostrar (no se guarda en Firebase)
        [JsonIgnore] public string Estado => IsActive ? "Activo" : "Inactivo";
    }
}
