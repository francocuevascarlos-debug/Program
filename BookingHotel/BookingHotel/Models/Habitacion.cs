using Newtonsoft.Json;

namespace BookingHotel.Models
{
    // Nodo "habitacion": catálogo de tipos de habitación (Sencilla, Doble, Suite...)
    public class Habitacion
    {
        [JsonProperty("idhabitacion")] public long IdHabitacion { get; set; }
        [JsonProperty("nombre")] public string Nombre { get; set; }
        [JsonProperty("capacidad")] public byte Capacidad { get; set; }

        // Solo para mostrar (no se guarda en Firebase)
        [JsonIgnore] public string Detalle => "Capacidad: " + Capacidad + (Capacidad == 1 ? " persona" : " personas");
    }
}
