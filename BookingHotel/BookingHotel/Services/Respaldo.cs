using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BookingHotel.Services
{
    public class ResultadoRespaldo
    {
        public string Json { get; set; }
        public List<string> Resumen { get; } = new List<string>();
        public int Total { get; set; }
    }

    // Copia de seguridad: lee los 6 nodos tal como están en Firebase y los junta en un solo JSON
    public static class Respaldo
    {
        static readonly string[] Nodos =
            { "usuario", "administrador", "hotel", "habitacion", "TipoHabitacion", "reserva" };

        public static async Task<ResultadoRespaldo> GenerarAsync(string generadoPor)
        {
            var raiz = new JObject();
            raiz["_meta"] = new JObject
            {
                ["aplicacion"] = "BookingHotel",
                ["base"] = "ReservasHotel",
                ["fecha"] = DateTime.UtcNow.ToString("o"),
                ["generadoPor"] = generadoPor ?? ""
            };

            var r = new ResultadoRespaldo();
            foreach (var nodo in Nodos)
            {
                var datos = await App.Firebase.Leer<JToken>(nodo);
                raiz[nodo] = datos ?? JValue.CreateNull();

                // cuenta solo registros reales (Firebase puede devolver huecos "null" en arreglos)
                int n = datos == null ? 0 : datos.Children().Count(c => c.Type != JTokenType.Null);
                r.Total += n;
                r.Resumen.Add(nodo + ": " + n + (n == 1 ? " registro" : " registros"));
            }

            r.Json = raiz.ToString(Formatting.Indented);
            return r;
        }
    }
}
