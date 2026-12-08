using System;
using System.Threading.Tasks;
using BookingHotel.Models;

namespace BookingHotel.Services
{
    public static class UsuarioService
    {
        // Devuelve el perfil del usuario con sesión iniciada; si no existe, lo crea.
        // El primer usuario del sistema queda como administrador (lo permiten las reglas).
        public static async Task<Usuario> AsegurarPerfilAsync(string correo, string nombreUsuario = null,
            string nombres = null, string apellidos = null, string clave = null)
        {
            var fb = App.Firebase;
            var existente = await Datos.Usuarios.ObtenerAsync(fb.Uid);
            if (existente != null) return existente;

            var u = new Usuario
            {
                Uid = fb.Uid,
                IdUsuario = IdGenerador.Nuevo(),
                NombreUsuario = nombreUsuario ?? correo.Split('@')[0],
                Nombres = nombres ?? "",
                Apellidos = apellidos ?? "",
                Correo = correo,
                Clave = string.IsNullOrEmpty(clave) ? "" : Seguridad.Hash(clave),
                IsActive = true,
                IsAdmin = true,
                FechaCreacion = DateTime.UtcNow.ToString("o")
            };
            try { await Datos.Usuarios.GuardarAsync(u); }
            catch (FirebaseException)
            {
                u.IsAdmin = false;       // ya había usuarios: se registra como cliente
                await Datos.Usuarios.GuardarAsync(u);
            }
            return u;
        }
    }
}
