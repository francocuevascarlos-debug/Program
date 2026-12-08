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
    // Mantenimiento de hoteles: lista, búsqueda, nuevo, editar y eliminar
    public class HotelesViewModel : BaseViewModel
    {
        List<Hotel> todos = new List<Hotel>();
        string filtro;
        bool cargado;

        public ObservableCollection<Hotel> Hoteles { get; } = new ObservableCollection<Hotel>();

        public string Filtro
        {
            get => filtro;
            set { if (SetProperty(ref filtro, value)) Aplicar(); }
        }

        public bool SinResultados => cargado && Hoteles.Count == 0;

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        public HotelesViewModel()
        {
            Titulo = "Hoteles";
            NuevoCommand = new AsyncCommand(() => Navegacion.AbrirAsync(
                new HotelFormPage { BindingContext = new HotelFormViewModel(null) }));
            EditarCommand = new AsyncCommand(p => Navegacion.AbrirAsync(
                new HotelFormPage { BindingContext = new HotelFormViewModel((Hotel)p) }));
            EliminarCommand = new AsyncCommand(p => EliminarAsync(p as Hotel));

            // El formulario avisa cuando guarda, para refrescar la lista
            MessagingCenter.Subscribe<HotelFormViewModel>(this, "HotelGuardado", async _ => await CargarAsync());
            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            todos = (await Datos.Hoteles.ListarAsync()).OrderBy(h => h.Nombre).ToList();
            cargado = true;
            Aplicar();
        });

        void Aplicar()
        {
            var f = (Filtro ?? "").Trim().ToLowerInvariant();
            var lista = todos.Where(h => f == ""
                || (h.Nombre ?? "").ToLowerInvariant().Contains(f)
                || (h.Localidad ?? "").ToLowerInvariant().Contains(f)
                || (h.Provincia ?? "").ToLowerInvariant().Contains(f));

            Hoteles.Clear();
            foreach (var h in lista) Hoteles.Add(h);
            OnPropertyChanged(nameof(SinResultados));
        }

        Task EliminarAsync(Hotel h) => EjecutarAsync(async () =>
        {
            if (h == null) return;
            if (!await Dialogos.ConfirmarAsync("Eliminar hotel", "¿Eliminar \"" + h.Nombre + "\"?")) return;

            // Integridad: no borrar un hotel que todavía se usa en otros nodos
            var tipos = await Datos.TiposHabitacion.ListarAsync();
            var reservas = await Datos.Reservas.ListarAsync();
            if (tipos.Any(t => t.HotelId == h.IdHotel) || reservas.Any(r => r.HotelId == h.IdHotel))
            {
                await Dialogos.AlertaAsync("No se puede eliminar",
                    "Este hotel tiene tipos de habitación o reservas asociadas. Elimínelos primero.");
                return;
            }

            await Datos.Hoteles.EliminarAsync(h);
            todos.Remove(h);
            Aplicar();
        });
    }
}
