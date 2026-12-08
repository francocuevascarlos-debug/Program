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
    // Mantenimiento de administradores: lista, búsqueda, nuevo, editar y eliminar
    public class AdministradoresViewModel : BaseViewModel
    {
        List<Administrador> todos = new List<Administrador>();
        string filtro;
        bool cargado;

        public ObservableCollection<Administrador> Administradores { get; } = new ObservableCollection<Administrador>();

        public string Filtro
        {
            get => filtro;
            set { if (SetProperty(ref filtro, value)) Aplicar(); }
        }

        public bool SinResultados => cargado && Administradores.Count == 0;

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        public AdministradoresViewModel()
        {
            Titulo = "Administradores";
            NuevoCommand = new AsyncCommand(() => Navegacion.AbrirAsync(
                new AdministradorFormPage { BindingContext = new AdministradorFormViewModel(null) }));
            EditarCommand = new AsyncCommand(p => Navegacion.AbrirAsync(
                new AdministradorFormPage { BindingContext = new AdministradorFormViewModel((Administrador)p) }));
            EliminarCommand = new AsyncCommand(p => EliminarAsync(p as Administrador));

            MessagingCenter.Subscribe<AdministradorFormViewModel>(this, "AdministradorGuardado", async _ => await CargarAsync());
            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            todos = (await Datos.Administradores.ListarAsync()).OrderBy(a => a.Nombre).ToList();
            cargado = true;
            Aplicar();
        });

        void Aplicar()
        {
            var f = (Filtro ?? "").Trim().ToLowerInvariant();
            var lista = todos.Where(a => f == "" || (a.Nombre ?? "").ToLowerInvariant().Contains(f));

            Administradores.Clear();
            foreach (var a in lista) Administradores.Add(a);
            OnPropertyChanged(nameof(SinResultados));
        }

        Task EliminarAsync(Administrador a) => EjecutarAsync(async () =>
        {
            if (a == null) return;
            if (!await Dialogos.ConfirmarAsync("Eliminar administrador", "¿Eliminar a \"" + a.Nombre + "\"?")) return;

            // Integridad: no borrar un administrador que todavía tiene hoteles a cargo
            var hoteles = await Datos.Hoteles.ListarAsync();
            if (hoteles.Any(h => h.AdministradorId == a.AdministradorId))
            {
                await Dialogos.AlertaAsync("No se puede eliminar",
                    "Este administrador tiene hoteles a su cargo. Reasígnelos o elimínelos primero.");
                return;
            }

            await Datos.Administradores.EliminarAsync(a);
            todos.Remove(a);
            Aplicar();
        });
    }
}
