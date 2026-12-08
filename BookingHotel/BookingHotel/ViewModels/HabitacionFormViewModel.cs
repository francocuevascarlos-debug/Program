using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Formulario para crear o editar una habitación (habitacion == null => nueva)
    public class HabitacionFormViewModel : BaseViewModel
    {
        readonly Habitacion original;
        string nombre, capacidad;

        public string Nombre { get => nombre; set => SetProperty(ref nombre, value); }
        public string Capacidad { get => capacidad; set => SetProperty(ref capacidad, value); }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public HabitacionFormViewModel(Habitacion habitacion)
        {
            original = habitacion;
            Titulo = habitacion == null ? "Nueva habitación" : "Editar habitación";

            if (habitacion != null)
            {
                Nombre = habitacion.Nombre;
                Capacidad = habitacion.Capacidad.ToString();
            }

            GuardarCommand = new AsyncCommand(() => GuardarAsync());
            CancelarCommand = new AsyncCommand(() => Navegacion.VolverAsync());
        }

        Task GuardarAsync() => EjecutarAsync(async () =>
        {
            int cap;
            var error = string.IsNullOrWhiteSpace(Nombre) ? "Escriba el nombre de la habitación."
                      : !int.TryParse((Capacidad ?? "").Trim(), out cap) || cap < 1 || cap > 20
                          ? "La capacidad debe ser un número entre 1 y 20."
                      : null;
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }
            cap = int.Parse(Capacidad.Trim());

            long id;
            if (original != null) id = original.IdHabitacion;
            else
            {
                var existentes = await Datos.Habitaciones.ListarAsync();
                id = existentes.Count == 0 ? 1 : existentes.Max(h => h.IdHabitacion) + 1;
            }

            var habitacion = new Habitacion { IdHabitacion = id, Nombre = Nombre.Trim(), Capacidad = (byte)cap };
            await Datos.Habitaciones.GuardarAsync(habitacion);

            MessagingCenter.Send(this, "HabitacionGuardada");
            await Navegacion.VolverAsync();
        });
    }
}
