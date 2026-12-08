using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using BookingHotel.Views;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Login y registro en una sola pantalla; EsRegistro decide qué panel se ve
    public class LoginRegisterViewModel : BaseViewModel
    {
        bool esRegistro;
        string correoLogin, claveLogin;
        string nombreUsuario, nombres, apellidos, correoRegistro, claveRegistro, confirmarClave;

        public bool EsRegistro
        {
            get => esRegistro;
            set { if (SetProperty(ref esRegistro, value)) OnPropertyChanged(nameof(MostrarLogin)); }
        }
        public bool MostrarLogin => !esRegistro;

        // Login
        public string CorreoLogin { get => correoLogin; set => SetProperty(ref correoLogin, value); }
        public string ClaveLogin { get => claveLogin; set => SetProperty(ref claveLogin, value); }

        // Registro
        public string NombreUsuario { get => nombreUsuario; set => SetProperty(ref nombreUsuario, value); }
        public string Nombres { get => nombres; set => SetProperty(ref nombres, value); }
        public string Apellidos { get => apellidos; set => SetProperty(ref apellidos, value); }
        public string CorreoRegistro { get => correoRegistro; set => SetProperty(ref correoRegistro, value); }
        public string ClaveRegistro { get => claveRegistro; set => SetProperty(ref claveRegistro, value); }
        public string ConfirmarClave { get => confirmarClave; set => SetProperty(ref confirmarClave, value); }

        public ICommand MostrarLoginCommand { get; }
        public ICommand MostrarRegistroCommand { get; }
        public ICommand IniciarSesionCommand { get; }
        public ICommand RegistrarCommand { get; }

        public LoginRegisterViewModel()
        {
            Titulo = "Acceso";
            MostrarLoginCommand = new Command(() => EsRegistro = false);
            MostrarRegistroCommand = new Command(() => EsRegistro = true);
            IniciarSesionCommand = new AsyncCommand(() => IniciarSesionAsync());
            RegistrarCommand = new AsyncCommand(() => RegistrarAsync());
        }

        Task IniciarSesionAsync() => EjecutarAsync(async () =>
        {
            var mail = (CorreoLogin ?? "").Trim();
            var error = !CorreoValido(mail) ? "Escriba un correo válido."
                      : string.IsNullOrEmpty(ClaveLogin) ? "Escriba su contraseña."
                      : null;
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }

            await App.Firebase.IniciarSesion(mail, ClaveLogin);
            var perfil = await UsuarioService.AsegurarPerfilAsync(mail);
            await EntrarAsync(perfil);
        });

        Task RegistrarAsync() => EjecutarAsync(async () =>
        {
            var mail = (CorreoRegistro ?? "").Trim();
            var error = string.IsNullOrWhiteSpace(NombreUsuario) ? "Escriba un nombre de usuario."
                      : string.IsNullOrWhiteSpace(Nombres) ? "Escriba sus nombres."
                      : string.IsNullOrWhiteSpace(Apellidos) ? "Escriba sus apellidos."
                      : !CorreoValido(mail) ? "Escriba un correo válido."
                      : (ClaveRegistro ?? "").Length < 6 ? "La contraseña debe tener al menos 6 caracteres."
                      : ClaveRegistro != ConfirmarClave ? "Las contraseñas no coinciden."
                      : null;
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }

            await App.Firebase.Registrar(mail, ClaveRegistro);
            var perfil = await UsuarioService.AsegurarPerfilAsync(
                mail, NombreUsuario.Trim(), Nombres.Trim(), Apellidos.Trim(), ClaveRegistro);
            await EntrarAsync(perfil);
        });

        async Task EntrarAsync(Usuario perfil)
        {
            if (!perfil.IsActive)
            {
                App.Firebase.CerrarSesion();
                await Dialogos.AlertaAsync("Cuenta desactivada", "Su cuenta está inactiva. Contacte al administrador.");
                return;
            }

            ClaveLogin = ClaveRegistro = ConfirmarClave = null;
            Sesion.Actual = perfil;
            Navegacion.CambiarRaiz(new NavigationPage(new MenuPrincipalPage()));
        }

        static bool CorreoValido(string correo) =>
            !string.IsNullOrEmpty(correo) && Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }
}
