using BookingHotel.Models;

namespace BookingHotel.Services
{
    // Un repositorio por cada nodo de la base de datos "ReservasHotel"
    public static class Datos
    {
        public static readonly Repositorio<Usuario> Usuarios =
            new Repositorio<Usuario>(App.Firebase, "usuario", u => u.Uid, (u, k) => u.Uid = k);

        public static readonly Repositorio<Administrador> Administradores =
            new Repositorio<Administrador>(App.Firebase, "administrador", a => a.AdministradorId.ToString());

        public static readonly Repositorio<Hotel> Hoteles =
            new Repositorio<Hotel>(App.Firebase, "hotel", h => h.IdHotel.ToString());

        public static readonly Repositorio<Habitacion> Habitaciones =
            new Repositorio<Habitacion>(App.Firebase, "habitacion", h => h.IdHabitacion.ToString());

        public static readonly Repositorio<TipoHabitacion> TiposHabitacion =
            new Repositorio<TipoHabitacion>(App.Firebase, "TipoHabitacion", t => t.Clave);

        public static readonly Repositorio<Reserva> Reservas =
            new Repositorio<Reserva>(App.Firebase, "reserva", r => r.IdReserva.ToString());
    }
}
