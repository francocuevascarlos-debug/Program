using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace BookingHotel.Services
{
    // Identificadores numéricos (bigint) únicos y crecientes
    public static class IdGenerador
    {
        static long ultimo;
        static readonly object candado = new object();
        public static long Nuevo()
        {
            lock (candado)
            {
                var ahora = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (ahora <= ultimo) ahora = ultimo + 1;
                ultimo = ahora;
                return ahora;
            }
        }
    }

    public static class Seguridad
    {
        public static string Hash(string texto)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }
    }

    public static class Fechas
    {
        public static string Texto(DateTime d) => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
