using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using BookingHotel.Views;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Mantenimiento de usuarios. Las cuentas nuevas se crean desde "Registrarse"
    // (crear una cuenta aquí cambiaría la sesión del administrador).
    public class UsuariosViewModel : BaseViewModel
    {
        List<Usuario> todos = new List<Usuario>();
        string filtro;
        bool cargado;

        public ObservableCollection<Usuario> Usuarios { get; } = new ObservableCollection<Usuario>();

        public string Filtro
        {
            get => filtro;
            set { if (SetProperty(ref filtro, value)) Aplicar(); }
        }

        public bool SinResultados => cargado && Usuarios.Count == 0;

        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        public UsuariosViewModel()
        {
            Titulo = "Usuarios";
            EditarCommand = new AsyncCommand(p => Navegacion.AbrirAsync(
                new UsuarioFormPage { BindingContext = new UsuarioFormViewModel((Usuario)p) }));
            EliminarCommand = new AsyncCommand(p => EliminarAsync(p as Usuario));

            MessagingCenter.Subscribe<UsuarioFormViewModel>(this, "UsuarioGuardado", async _ => await CargarAsync());
            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            todos = (await Datos.Usuarios.ListarAsync()).OrderBy(u => u.NombreUsuario).ToList();
            cargado = true;
            Aplicar();
        });

        void Aplicar()
        {
            var f = (Filtro ?? "").Trim().ToLowerInvariant();
            var lista = todos.Where(u => f == ""
                || (u.NombreUsuario ?? "").ToLowerInvariant().Contains(f)
                || u.NombreCompleto.ToLowerInvariant().Contains(f)
                || (u.Correo ?? "").ToLowerInvariant().Contains(f));

            Usuarios.Clear();
            foreach (var u in lista) Usuarios.Add(u);
            OnPropertyChanged(nameof(SinResultados));
        }

        Task EliminarAsync(Usuario u) => EjecutarAsync(async () =>
        {
            if (u == null) return;
            if (u.Uid == App.Firebase.Uid)
            {
                await Dialogos.AlertaAsync("No se puede eliminar", "No puede eliminar su propia cuenta mientras tiene la sesión iniciada.");
                return;
            }
            if (!await Dialogos.ConfirmarAsync("Eliminar usuario", "¿Eliminar el perfil de \"" + u.NombreUsuario + "\"?")) return;

            // Integridad: no borrar un usuario que tiene reservas
            var reservas = await Datos.Reservas.ListarAsync();
            if (reservas.Any(r => r.ClienteId == u.IdUsuario))
            {
                await Dialogos.AlertaAsync("No se puede eliminar",
                    "Este usuario tiene reservas registradas. Puede desactivarlo en lugar de eliminarlo.");
                return;
            }

            await Datos.Usuarios.EliminarAsync(u);
            todos.Remove(u);
            Aplicar();
            await Dialogos.AlertaAsync("Perfil eliminado",
                "Se eliminó el perfil. Para bloquear su acceso por completo, elimine también la cuenta en Firebase Authentication o use la opción Desactivar.");
        });
    }
}
