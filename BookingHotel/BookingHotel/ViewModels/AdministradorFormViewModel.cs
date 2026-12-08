using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Formulario para crear o editar un administrador (administrador == null => nuevo)
    public class AdministradorFormViewModel : BaseViewModel
    {
        readonly Administrador original;
        string nombre;
        bool isActive = true;

        public string Nombre { get => nombre; set => SetProperty(ref nombre, value); }
        public bool IsActive { get => isActive; set => SetProperty(ref isActive, value); }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public AdministradorFormViewModel(Administrador administrador)
        {
            original = administrador;
            Titulo = administrador == null ? "Nuevo administrador" : "Editar administrador";

            if (administrador != null)
            {
                Nombre = administrador.Nombre;
                IsActive = administrador.IsActive;
            }

            GuardarCommand = new AsyncCommand(() => GuardarAsync());
            CancelarCommand = new AsyncCommand(() => Navegacion.VolverAsync());
        }

        Task GuardarAsync() => EjecutarAsync(async () =>
        {
            if (string.IsNullOrWhiteSpace(Nombre))
            {
                await Dialogos.AlertaAsync("Revise los datos", "Escriba el nombre del administrador.");
                return;
            }

            long id;
            if (original != null) id = original.AdministradorId;
            else
            {
                var existentes = await Datos.Administradores.ListarAsync();
                id = existentes.Count == 0 ? 1 : existentes.Max(a => a.AdministradorId) + 1;
            }

            var admin = new Administrador { AdministradorId = id, Nombre = Nombre.Trim(), IsActive = IsActive };
            await Datos.Administradores.GuardarAsync(admin);

            MessagingCenter.Send(this, "AdministradorGuardado");
            await Navegacion.VolverAsync();
        });
    }
}
