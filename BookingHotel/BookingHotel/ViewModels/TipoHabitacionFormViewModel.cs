using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Formulario de tipo de habitación (tipo == null => nuevo).
    // La clave es hotel_id + habitacion_id, por eso al editar el hotel y la habitación no se cambian.
    public class TipoHabitacionFormViewModel : BaseViewModel
    {
        readonly TipoHabitacion original;
        string descripcion, precio, numHabitaciones;
        Hotel hotelSeleccionado;
        Habitacion habitacionSeleccionada;

        public ObservableCollection<Hotel> Hoteles { get; } = new ObservableCollection<Hotel>();
        public ObservableCollection<Habitacion> Habitaciones { get; } = new ObservableCollection<Habitacion>();

        public bool EsNuevo => original == null;

        public Hotel HotelSeleccionado { get => hotelSeleccionado; set => SetProperty(ref hotelSeleccionado, value); }
        public Habitacion HabitacionSeleccionada { get => habitacionSeleccionada; set => SetProperty(ref habitacionSeleccionada, value); }
        public string Descripcion { get => descripcion; set => SetProperty(ref descripcion, value); }
        public string Precio { get => precio; set => SetProperty(ref precio, value); }
        public string NumHabitaciones { get => numHabitaciones; set => SetProperty(ref numHabitaciones, value); }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public TipoHabitacionFormViewModel(TipoHabitacion tipo)
        {
            original = tipo;
            Titulo = tipo == null ? "Nuevo tipo de habitación" : "Editar tipo de habitación";

            if (tipo != null)
            {
                Descripcion = tipo.Descripcion;
                Precio = tipo.Precio.ToString(CultureInfo.InvariantCulture);
                NumHabitaciones = tipo.NumHabitaciones.ToString();
            }

            GuardarCommand = new AsyncCommand(() => GuardarAsync());
            CancelarCommand = new AsyncCommand(() => Navegacion.VolverAsync());
            _ = CargarListasAsync();
        }

        Task CargarListasAsync() => EjecutarAsync(async () =>
        {
            foreach (var h in (await Datos.Hoteles.ListarAsync()).OrderBy(h => h.Nombre)) Hoteles.Add(h);
            foreach (var h in (await Datos.Habitaciones.ListarAsync()).OrderBy(h => h.Nombre)) Habitaciones.Add(h);

            if (original != null)
            {
                HotelSeleccionado = Hoteles.FirstOrDefault(h => h.IdHotel == original.HotelId);
                HabitacionSeleccionada = Habitaciones.FirstOrDefault(h => h.IdHabitacion == original.HabitacionId);
            }
        });

        Task GuardarAsync() => EjecutarAsync(async () =>
        {
            double valorPrecio;
            int cantidad;
            bool precioOk = double.TryParse((Precio ?? "").Trim().Replace(',', '.'),
                NumberStyles.Float, CultureInfo.InvariantCulture, out valorPrecio);
            bool cantidadOk = int.TryParse((NumHabitaciones ?? "").Trim(), out cantidad);

            var error = HotelSeleccionado == null ? "Elija el hotel."
                      : HabitacionSeleccionada == null ? "Elija la habitación."
                      : string.IsNullOrWhiteSpace(Descripcion) ? "Escriba una descripción."
                      : !precioOk || valorPrecio < 0 ? "El precio debe ser un número mayor o igual a 0."
                      : !cantidadOk || cantidad < 1 || cantidad > 255 ? "La cantidad de habitaciones debe estar entre 1 y 255."
                      : null;
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }

            var tipo = new TipoHabitacion
            {
                HotelId = HotelSeleccionado.IdHotel,
                HabitacionId = HabitacionSeleccionada.IdHabitacion,
                Descripcion = Descripcion.Trim(),
                Precio = valorPrecio,
                NumHabitaciones = (byte)cantidad
            };

            if (EsNuevo)
            {
                // Clave compuesta: no puede repetirse la pareja hotel + habitación
                if (await Datos.TiposHabitacion.ObtenerAsync(tipo.Clave) != null)
                {
                    await Dialogos.AlertaAsync("Ya existe", "Ese hotel ya tiene asociada esa habitación. Edite el registro existente.");
                    return;
                }
            }
            else
            {
                // No dejar menos habitaciones de las que ya se reservaron en una sola reserva
                var reservas = await Datos.Reservas.ListarAsync();
                var maxReservado = reservas
                    .Where(r => r.HotelId == tipo.HotelId && r.HabitacionId == tipo.HabitacionId)
                    .Select(r => r.Cantidad).DefaultIfEmpty(0).Max();
                if (cantidad < maxReservado)
                {
                    await Dialogos.AlertaAsync("Cantidad insuficiente",
                        "Hay una reserva de " + maxReservado + " habitaciones de este tipo. La cantidad no puede ser menor.");
                    return;
                }
            }

            await Datos.TiposHabitacion.GuardarAsync(tipo);
            MessagingCenter.Send(this, "TipoHabitacionGuardado");
            await Navegacion.VolverAsync();
        });
    }
}
