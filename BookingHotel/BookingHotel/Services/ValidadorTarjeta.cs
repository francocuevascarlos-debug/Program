using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace BookingHotel.Services
{
    // Validaciones de tarjeta hechas en el dispositivo (formato, algoritmo de Luhn y vencimiento)
    public static class ValidadorTarjeta
    {
        public static string SoloDigitos(string texto) =>
            new string((texto ?? "").Where(char.IsDigit).ToArray());

        public static bool NumeroValido(string digitos)
        {
            if (digitos == null || digitos.Length < 13 || digitos.Length > 19) return false;
            int suma = 0; bool doblar = false;
            for (int i = digitos.Length - 1; i >= 0; i--)
            {
                int n = digitos[i] - '0';
                if (doblar) { n *= 2; if (n > 9) n -= 9; }
                suma += n; doblar = !doblar;
            }
            return suma % 10 == 0;
        }

        // Formato MM/AA; vale hasta el último día del mes indicado
        public static bool VencimientoValido(string texto)
        {
            var m = Regex.Match((texto ?? "").Trim(), @"^(0[1-9]|1[0-2])/(\d{2})$");
            if (!m.Success) return false;
            int mes = int.Parse(m.Groups[1].Value), anio = 2000 + int.Parse(m.Groups[2].Value);
            var ultimoDia = new DateTime(anio, mes, 1).AddMonths(1).AddDays(-1);
            return ultimoDia >= DateTime.Today;
        }

        public static bool EsAmex(string digitos) => digitos.StartsWith("34") || digitos.StartsWith("37");

        public static bool CvvValido(string cvv, string digitos)
        {
            var c = SoloDigitos(cvv);
            return c == (cvv ?? "").Trim() && c.Length == (EsAmex(digitos) ? 4 : 3);
        }
    }
}
