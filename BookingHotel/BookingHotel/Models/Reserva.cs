using System;
using System.Globalization;
using Newtonsoft.Json;

namespace BookingHotel.Models
{
    // Nodo "reserva". Las fechas se guardan como texto ISO "aaaa-MM-dd".
    public class Reserva
    {
        [JsonProperty("idreserva")] public long IdReserva { get; set; }
        [JsonProperty("fechainicio")] public string FechaInicio { get; set; }
        [JsonProperty("fechafin")] public string FechaFin { get; set; }
        [JsonProperty("precio")] public double Precio { get; set; }          // total de la reserva
        [JsonProperty("ocupacion")] public byte Ocupacion { get; set; }      // personas
        [JsonProperty("nombretomador")] public string NombreTomador { get; set; }
        [JsonProperty("cantidad")] public int Cantidad { get; set; }         // habitaciones reservadas
        [JsonProperty("cliente_id")] public long ClienteId { get; set; }
        [JsonProperty("hotel_id")] public long HotelId { get; set; }
        [JsonProperty("habitacion_id")] public long HabitacionId { get; set; }

        // Pago (simulado). Nunca se guarda el número completo de la tarjeta, el vencimiento ni el CVV.
        [JsonProperty("is_pagado")] public bool IsPagado { get; set; }
        [JsonProperty("metodopago")] public string MetodoPago { get; set; }          // "Tarjeta" | "Transferencia"
        [JsonProperty("referenciapago")] public string ReferenciaPago { get; set; }  // "**** 4242" o nº de referencia
        [JsonProperty("fechapago")] public string FechaPago { get; set; }            // ISO 8601 (UTC)

        [JsonIgnore] public DateTime Inicio =>
            DateTime.ParseExact(FechaInicio, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        [JsonIgnore] public DateTime Fin =>
            DateTime.ParseExact(FechaFin, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        [JsonIgnore] public int Noches => (Fin - Inicio).Days;
    }
}
