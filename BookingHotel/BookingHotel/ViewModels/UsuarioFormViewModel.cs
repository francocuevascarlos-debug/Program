using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Edición de un usuario. El correo no se cambia (es el de su cuenta en Firebase Authentication).
    // Un administrador no puede quitarse a sí mismo el rol ni desactivarse.
    public class UsuarioFormViewModel : BaseViewModel
    {
        readonly Usuario original;
        string nombreUsuario, nombres, apellidos;
        bool isActive, isAdmin;

        public string Correo => original.Correo;
        public bool PuedeCambiarRol => original.Uid != App.Firebase.Uid;
        public string AvisoPropio => PuedeCambiarRol ? "" : "Es su propia cuenta: no puede cambiar su rol ni desactivarla.";

        public string NombreUsuario { get => nombreUsuario; set => SetProperty(ref nombreUsuario, value); }
        public string Nombres { get => nombres; set => SetProperty(ref nombres, value); }
        public string Apellidos { get => apellidos; set => SetProperty(ref apellidos, value); }
        public bool IsActive { get => isActive; set => SetProperty(ref isActive, value); }
        public bool IsAdmin { get => isAdmin; set => SetProperty(ref isAdmin, value); }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public UsuarioFormViewModel(Usuario usuario)
        {
            original = usuario;
            Titulo = "Editar usuario";
            NombreUsuario = usuario.NombreUsuario;
            Nombres = usuario.Nombres;
            Apellidos = usuario.Apellidos;
            IsActive = usuario.IsActive;
            IsAdmin = usuario.IsAdmin;

            GuardarCommand = new AsyncCommand(() => GuardarAsync());
            CancelarCommand = new AsyncCommand(() => Navegacion.VolverAsync());
        }

        Task GuardarAsync() => EjecutarAsync(async () =>
        {
            var error = string.IsNullOrWhiteSpace(NombreUsuario) ? "Escriba el nombre de usuario."
                      : string.IsNullOrWhiteSpace(Nombres) ? "Escriba los nombres."
                      : string.IsNullOrWhiteSpace(Apellidos) ? "Escriba los apellidos."
                      : null;
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }

            var u = new Usuario
            {
                Uid = original.Uid,
                IdUsuario = original.IdUsuario,
                NombreUsuario = NombreUsuario.Trim(),
                Nombres = Nombres.Trim(),
                Apellidos = Apellidos.Trim(),
                Correo = original.Correo,
                Clave = original.Clave,
                FechaCreacion = original.FechaCreacion,
                IsActive = PuedeCambiarRol ? IsActive : original.IsActive,
                IsAdmin = PuedeCambiarRol ? IsAdmin : original.IsAdmin
            };

            await Datos.Usuarios.GuardarAsync(u);
            if (!PuedeCambiarRol) Sesion.Actual = u;   // se editó a sí mismo

            MessagingCenter.Send(this, "UsuarioGuardado");
            await Navegacion.VolverAsync();
        });
    }
}
