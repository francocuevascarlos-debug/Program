using Newtonsoft.Json;

namespace BookingHotel.Models
{
    // Nodo "hotel"
    public class Hotel
    {
        [JsonProperty("idhotel")] public long IdHotel { get; set; }
        [JsonProperty("nombre")] public string Nombre { get; set; }
        [JsonProperty("descripcion")] public string Descripcion { get; set; }
        [JsonProperty("categoria")] public byte Categoria { get; set; }
        [JsonProperty("domicilio")] public string Domicilio { get; set; }
        [JsonProperty("localidad")] public string Localidad { get; set; }
        [JsonProperty("provincia")] public string Provincia { get; set; }
        [JsonProperty("codpostal")] public string CodPostal { get; set; }
        [JsonProperty("telefono")] public string Telefono { get; set; }
        [JsonProperty("administrador_id")] public long AdministradorId { get; set; }

        // Solo para mostrar (no se guardan en Firebase)
        [JsonIgnore] public string Estrellas => new string('\u2605', Categoria);
        [JsonIgnore] public string Ubicacion => Localidad + ", " + Provincia;
        [JsonIgnore] public string Foto =>
            IdHotel >= 1 && IdHotel <= 7 ? "hotel" + IdHotel + ".png" : "habitacion.png";
    }
}
