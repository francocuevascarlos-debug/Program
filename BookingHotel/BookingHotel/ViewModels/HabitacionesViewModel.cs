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
    // Mantenimiento del catálogo de habitaciones: lista, búsqueda, nuevo, editar y eliminar
    public class HabitacionesViewModel : BaseViewModel
    {
        List<Habitacion> todas = new List<Habitacion>();
        string filtro;
        bool cargado;

        public ObservableCollection<Habitacion> Habitaciones { get; } = new ObservableCollection<Habitacion>();

        public string Filtro
        {
            get => filtro;
            set { if (SetProperty(ref filtro, value)) Aplicar(); }
        }

        public bool SinResultados => cargado && Habitaciones.Count == 0;

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        public HabitacionesViewModel()
        {
            Titulo = "Habitaciones";
            NuevoCommand = new AsyncCommand(() => Navegacion.AbrirAsync(
                new HabitacionFormPage { BindingContext = new HabitacionFormViewModel(null) }));
            EditarCommand = new AsyncCommand(p => Navegacion.AbrirAsync(
                new HabitacionFormPage { BindingContext = new HabitacionFormViewModel((Habitacion)p) }));
            EliminarCommand = new AsyncCommand(p => EliminarAsync(p as Habitacion));

            MessagingCenter.Subscribe<HabitacionFormViewModel>(this, "HabitacionGuardada", async _ => await CargarAsync());
            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            todas = (await Datos.Habitaciones.ListarAsync()).OrderBy(h => h.Nombre).ToList();
            cargado = true;
            Aplicar();
        });

        void Aplicar()
        {
            var f = (Filtro ?? "").Trim().ToLowerInvariant();
            var lista = todas.Where(h => f == "" || (h.Nombre ?? "").ToLowerInvariant().Contains(f));

            Habitaciones.Clear();
            foreach (var h in lista) Habitaciones.Add(h);
            OnPropertyChanged(nameof(SinResultados));
        }

        Task EliminarAsync(Habitacion h) => EjecutarAsync(async () =>
        {
            if (h == null) return;
            if (!await Dialogos.ConfirmarAsync("Eliminar habitación", "¿Eliminar \"" + h.Nombre + "\"?")) return;

            // Integridad: no borrar una habitación que algún hotel ya ofrece
            var tipos = await Datos.TiposHabitacion.ListarAsync();
            if (tipos.Any(t => t.HabitacionId == h.IdHabitacion))
            {
                await Dialogos.AlertaAsync("No se puede eliminar",
                    "Esta habitación está asociada a uno o más hoteles. Elimine primero esas asociaciones.");
                return;
            }

            await Datos.Habitaciones.EliminarAsync(h);
            todas.Remove(h);
            Aplicar();
        });
    }
}
