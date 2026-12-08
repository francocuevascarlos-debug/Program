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
    // Fila de la lista: el tipo de habitación junto con los nombres del hotel y la habitación
    public class TipoHabitacionItem
    {
        public TipoHabitacion Tipo { get; set; }
        public string HotelNombre { get; set; }
        public string HabitacionNombre { get; set; }

        public string Encabezado => HotelNombre + " — " + HabitacionNombre;
        public string Detalle => "$" + Tipo.Precio.ToString("N2") + " por noche · "
                                 + Tipo.NumHabitaciones + " habitaciones";
        public string Descripcion => Tipo.Descripcion;
    }

    // Mantenimiento de tipos de habitación (asociación hotel-habitación)
    public class TiposHabitacionViewModel : BaseViewModel
    {
        List<TipoHabitacionItem> todos = new List<TipoHabitacionItem>();
        string filtro;
        bool cargado;

        public ObservableCollection<TipoHabitacionItem> Tipos { get; } = new ObservableCollection<TipoHabitacionItem>();

        public string Filtro
        {
            get => filtro;
            set { if (SetProperty(ref filtro, value)) Aplicar(); }
        }

        public bool SinResultados => cargado && Tipos.Count == 0;

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        public TiposHabitacionViewModel()
        {
            Titulo = "Tipo de habitación";
            NuevoCommand = new AsyncCommand(() => Navegacion.AbrirAsync(
                new TipoHabitacionFormPage { BindingContext = new TipoHabitacionFormViewModel(null) }));
            EditarCommand = new AsyncCommand(p => Navegacion.AbrirAsync(
                new TipoHabitacionFormPage { BindingContext = new TipoHabitacionFormViewModel(((TipoHabitacionItem)p).Tipo) }));
            EliminarCommand = new AsyncCommand(p => EliminarAsync(p as TipoHabitacionItem));

            MessagingCenter.Subscribe<TipoHabitacionFormViewModel>(this, "TipoHabitacionGuardado", async _ => await CargarAsync());
            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            var hoteles = (await Datos.Hoteles.ListarAsync()).ToDictionary(h => h.IdHotel, h => h.Nombre);
            var habitaciones = (await Datos.Habitaciones.ListarAsync()).ToDictionary(h => h.IdHabitacion, h => h.Nombre);
            var tipos = await Datos.TiposHabitacion.ListarAsync();

            todos = tipos.Select(t => new TipoHabitacionItem
            {
                Tipo = t,
                HotelNombre = hoteles.ContainsKey(t.HotelId) ? hoteles[t.HotelId] : "Hotel #" + t.HotelId,
                HabitacionNombre = habitaciones.ContainsKey(t.HabitacionId) ? habitaciones[t.HabitacionId] : "Habitación #" + t.HabitacionId
            }).OrderBy(i => i.HotelNombre).ThenBy(i => i.HabitacionNombre).ToList();

            cargado = true;
            Aplicar();
        });

        void Aplicar()
        {
            var f = (Filtro ?? "").Trim().ToLowerInvariant();
            var lista = todos.Where(i => f == ""
                || (i.HotelNombre ?? "").ToLowerInvariant().Contains(f)
                || (i.HabitacionNombre ?? "").ToLowerInvariant().Contains(f));

            Tipos.Clear();
            foreach (var i in lista) Tipos.Add(i);
            OnPropertyChanged(nameof(SinResultados));
        }

        Task EliminarAsync(TipoHabitacionItem item) => EjecutarAsync(async () =>
        {
            if (item == null) return;
            if (!await Dialogos.ConfirmarAsync("Eliminar tipo de habitación", "¿Eliminar \"" + item.Encabezado + "\"?")) return;

            // Integridad: no borrar un tipo que ya tiene reservas
            var t = item.Tipo;
            var reservas = await Datos.Reservas.ListarAsync();
            if (reservas.Any(r => r.HotelId == t.HotelId && r.HabitacionId == t.HabitacionId))
            {
                await Dialogos.AlertaAsync("No se puede eliminar",
                    "Este tipo de habitación tiene reservas asociadas. Elimine primero esas reservas.");
                return;
            }

            await Datos.TiposHabitacion.EliminarAsync(t);
            todos.Remove(item);
            Aplicar();
        });
    }
}
