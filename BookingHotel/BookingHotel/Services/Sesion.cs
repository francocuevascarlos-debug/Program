using BookingHotel.Models;

namespace BookingHotel.Services
{
    // Usuario que tiene la sesión iniciada
    public static class Sesion
    {
        public static Usuario Actual { get; set; }
        public static bool EsAdmin => Actual != null && Actual.IsAdmin;

        public static void Cerrar()
        {
            App.Firebase.CerrarSesion();
            Actual = null;
        }
    }
}
