using Newtonsoft.Json;

namespace BookingHotel.Models
{
    // Nodo "TipoHabitacion": asocia un hotel con una habitación.
    // Clave primaria compuesta: hotel_id + habitacion_id  (clave del nodo: "hotel_habitacion")
    public class TipoHabitacion
    {
        [JsonProperty("hotel_id")] public long HotelId { get; set; }
        [JsonProperty("habitacion_id")] public long HabitacionId { get; set; }
        [JsonProperty("descripcion")] public string Descripcion { get; set; }
        [JsonProperty("precio")] public double Precio { get; set; }
        [JsonProperty("numhabitaciones")] public byte NumHabitaciones { get; set; }

        [JsonIgnore] public string Clave => HotelId + "_" + HabitacionId;
    }
}
