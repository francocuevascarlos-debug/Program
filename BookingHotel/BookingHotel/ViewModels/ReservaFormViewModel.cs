using System;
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
    // Opción del selector de habitación: lo que el hotel elegido ofrece
    public class OpcionTipo
    {
        public TipoHabitacion Tipo { get; set; }
        public Habitacion Habitacion { get; set; }
        public string Texto => Habitacion.Nombre + " · $" + Tipo.Precio.ToString("N2")
                               + " · cap. " + Habitacion.Capacidad;
    }

    // Formulario de reserva (reserva == null => nueva).
    // El cliente solo reserva a su nombre; el administrador elige el cliente.
    public class ReservaFormViewModel : BaseViewModel
    {
        readonly Reserva original;
        readonly Hotel hotelInicial;     // hotel elegido en el catálogo (opcional)
        List<TipoHabitacion> todosTipos = new List<TipoHabitacion>();
        Dictionary<long, Habitacion> habitacionesPorId = new Dictionary<long, Habitacion>();

        Usuario clienteSeleccionado;
        Hotel hotelSeleccionado;
        OpcionTipo tipoSeleccionado;
        DateTime fechaInicio, fechaFin;
        string cantidad = "1", ocupacion = "1", nombreTomador;
        string resumen = "Elija hotel, habitación y fechas para ver el total.";

        public bool EsAdmin => Sesion.EsAdmin;
        public bool EsNuevo => original == null;
        public DateTime FechaMinima => EsNuevo ? DateTime.Today : new DateTime(2000, 1, 1);

        public ObservableCollection<Usuario> Clientes { get; } = new ObservableCollection<Usuario>();
        public ObservableCollection<Hotel> Hoteles { get; } = new ObservableCollection<Hotel>();
        public ObservableCollection<OpcionTipo> Tipos { get; } = new ObservableCollection<OpcionTipo>();

        public Usuario ClienteSeleccionado { get => clienteSeleccionado; set => SetProperty(ref clienteSeleccionado, value); }

        public Hotel HotelSeleccionado
        {
            get => hotelSeleccionado;
            set { if (SetProperty(ref hotelSeleccionado, value)) ActualizarTipos(); }
        }

        public OpcionTipo TipoSeleccionado
        {
            get => tipoSeleccionado;
            set { if (SetProperty(ref tipoSeleccionado, value)) Recalcular(); }
        }

        public DateTime FechaInicio
        {
            get => fechaInicio;
            set
            {
                if (!SetProperty(ref fechaInicio, value)) return;
                if (fechaFin.Date <= value.Date) FechaFin = value.Date.AddDays(1);   // la salida siempre es posterior
                Recalcular();
            }
        }

        public DateTime FechaFin
        {
            get => fechaFin;
            set { if (SetProperty(ref fechaFin, value)) Recalcular(); }
        }

        public string Cantidad { get => cantidad; set { if (SetProperty(ref cantidad, value)) Recalcular(); } }
        public string Ocupacion { get => ocupacion; set => SetProperty(ref ocupacion, value); }
        public string NombreTomador { get => nombreTomador; set => SetProperty(ref nombreTomador, value); }
        public string Resumen { get => resumen; set => SetProperty(ref resumen, value); }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public ReservaFormViewModel(Reserva reserva, Hotel hotelInicial = null)
        {
            original = reserva;
            this.hotelInicial = hotelInicial;
            Titulo = reserva != null ? "Editar reserva" : hotelInicial != null ? "Reservar" : "Nueva reserva";

            if (reserva != null)
            {
                fechaInicio = reserva.Inicio;
                fechaFin = reserva.Fin;
                cantidad = reserva.Cantidad.ToString();
                ocupacion = reserva.Ocupacion.ToString();
                nombreTomador = reserva.NombreTomador;
            }
            else
            {
                fechaInicio = DateTime.Today;
                fechaFin = DateTime.Today.AddDays(1);
                if (!EsAdmin && Sesion.Actual != null)
                    nombreTomador = string.IsNullOrWhiteSpace(Sesion.Actual.NombreCompleto)
                        ? Sesion.Actual.NombreUsuario : Sesion.Actual.NombreCompleto;
            }

            GuardarCommand = new AsyncCommand(() => GuardarAsync());
            CancelarCommand = new AsyncCommand(() => Navegacion.VolverAsync());
            _ = CargarListasAsync();
        }

        Task CargarListasAsync() => EjecutarAsync(async () =>
        {
            habitacionesPorId = (await Datos.Habitaciones.ListarAsync()).GroupBy(h => h.IdHabitacion)
                .ToDictionary(g => g.Key, g => g.First());
            todosTipos = await Datos.TiposHabitacion.ListarAsync();

            foreach (var h in (await Datos.Hoteles.ListarAsync()).OrderBy(h => h.Nombre)) Hoteles.Add(h);

            if (EsAdmin)
            {
                var usuarios = await Datos.Usuarios.ListarAsync();
                foreach (var u in usuarios
                    .Where(u => u.IsActive || (original != null && u.IdUsuario == original.ClienteId))
                    .OrderBy(u => u.NombreUsuario))
                    Clientes.Add(u);
            }

            if (original != null)
            {
                ClienteSeleccionado = Clientes.FirstOrDefault(u => u.IdUsuario == original.ClienteId);
                HotelSeleccionado = Hoteles.FirstOrDefault(h => h.IdHotel == original.HotelId);   // llena Tipos
                TipoSeleccionado = Tipos.FirstOrDefault(t => t.Tipo.HabitacionId == original.HabitacionId);
            }
            else if (hotelInicial != null)
            {
                // viene del catálogo: el hotel ya queda elegido y se ofrecen sus habitaciones
                HotelSeleccionado = Hoteles.FirstOrDefault(h => h.IdHotel == hotelInicial.IdHotel);
            }
        });

        void ActualizarTipos()
        {
            TipoSeleccionado = null;
            Tipos.Clear();
            if (HotelSeleccionado == null) return;

            foreach (var t in todosTipos.Where(t => t.HotelId == HotelSeleccionado.IdHotel))
            {
                Habitacion hab;
                if (!habitacionesPorId.TryGetValue(t.HabitacionId, out hab))
                    hab = new Habitacion { IdHabitacion = t.HabitacionId, Nombre = "Habitación #" + t.HabitacionId, Capacidad = 1 };
                Tipos.Add(new OpcionTipo { Tipo = t, Habitacion = hab });
            }
        }

        void Recalcular()
        {
            int cant;
            if (TipoSeleccionado == null || FechaFin.Date <= FechaInicio.Date)
                Resumen = "Elija hotel, habitación y fechas para ver el total.";
            else if (!int.TryParse((Cantidad ?? "").Trim(), out cant) || cant < 1)
                Resumen = "Escriba la cantidad de habitaciones.";
            else
            {
                var noches = (FechaFin.Date - FechaInicio.Date).Days;
                var total = noches * TipoSeleccionado.Tipo.Precio * cant;
                Resumen = noches + (noches == 1 ? " noche" : " noches") + " × $" + TipoSeleccionado.Tipo.Precio.ToString("N2")
                          + " × " + cant + (cant == 1 ? " habitación" : " habitaciones")
                          + " = $" + total.ToString("N2");
            }
        }

        Task GuardarAsync() => EjecutarAsync(async () =>
        {
            int cant, personas;
            bool cantOk = int.TryParse((Cantidad ?? "").Trim(), out cant);
            bool persOk = int.TryParse((Ocupacion ?? "").Trim(), out personas);
            var cliente = EsAdmin ? ClienteSeleccionado : Sesion.Actual;
            var tipo = TipoSeleccionado == null ? null : TipoSeleccionado.Tipo;

            var error = cliente == null ? "Elija el cliente."
                      : HotelSeleccionado == null ? "Elija el hotel."
                      : tipo == null ? "Elija el tipo de habitación."
                      : FechaFin.Date <= FechaInicio.Date ? "La fecha de salida debe ser posterior a la de entrada."
                      : EsNuevo && FechaInicio.Date < DateTime.Today ? "La fecha de entrada no puede ser anterior a hoy."
                      : !cantOk || cant < 1 ? "La cantidad de habitaciones debe ser al menos 1."
                      : cant > tipo.NumHabitaciones ? "Este hotel solo tiene " + tipo.NumHabitaciones + " habitaciones de este tipo."
                      : !persOk || personas < 1 || personas > 20 ? "Las personas deben ser entre 1 y 20."
                      : personas > TipoSeleccionado.Habitacion.Capacidad * cant
                          ? "Con " + cant + " habitación(es) caben como máximo " + (TipoSeleccionado.Habitacion.Capacidad * cant) + " personas."
                      : string.IsNullOrWhiteSpace(NombreTomador) ? "Escriba el nombre de quien reserva."
                      : null;
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }

            // Disponibilidad: noche por noche, sin contar esta misma reserva si se está editando
            var reservas = await Datos.Reservas.ListarAsync();
            var mismas = reservas.Where(r => r.HotelId == tipo.HotelId && r.HabitacionId == tipo.HabitacionId
                                             && (original == null || r.IdReserva != original.IdReserva)).ToList();
            int libres = tipo.NumHabitaciones;
            for (var d = FechaInicio.Date; d < FechaFin.Date; d = d.AddDays(1))
            {
                int ocupadas = mismas.Where(r => r.Inicio <= d && d < r.Fin).Sum(r => r.Cantidad);
                libres = Math.Min(libres, tipo.NumHabitaciones - ocupadas);
            }
            if (cant > libres)
            {
                await Dialogos.AlertaAsync("Sin disponibilidad", libres <= 0
                    ? "No hay habitaciones de este tipo disponibles en esas fechas."
                    : "Solo quedan " + libres + " habitaciones de este tipo disponibles en esas fechas.");
                return;
            }

            long id;
            if (original != null) id = original.IdReserva;
            else id = reservas.Count == 0 ? 1 : reservas.Max(r => r.IdReserva) + 1;

            var noches = (FechaFin.Date - FechaInicio.Date).Days;
            var reserva = new Reserva
            {
                IdReserva = id,
                FechaInicio = Fechas.Texto(FechaInicio),
                FechaFin = Fechas.Texto(FechaFin),
                Precio = noches * tipo.Precio * cant,
                Ocupacion = (byte)personas,
                NombreTomador = NombreTomador.Trim(),
                Cantidad = cant,
                ClienteId = cliente.IdUsuario,
                HotelId = tipo.HotelId,
                HabitacionId = tipo.HabitacionId
            };

            await Datos.Reservas.GuardarAsync(reserva);
            MessagingCenter.Send(this, "ReservaGuardada");

            ReservaItem aPagar = null;
            if (EsNuevo)
            {
                var detalle = HotelSeleccionado.Nombre + "\n" + Fechas.Texto(FechaInicio) + " → " + Fechas.Texto(FechaFin)
                              + "\nTotal: $" + reserva.Precio.ToString("N2");
                if (EsAdmin)
                    await Dialogos.AlertaAsync("¡Reserva confirmada!", detalle);
                else if (await Dialogos.ConfirmarAsync("¡Reserva confirmada!", detalle + "\n\n¿Desea pagar ahora?",
                                                       "Pagar ahora", "Más tarde"))
                    aPagar = new ReservaItem
                    {
                        Reserva = reserva,
                        HotelNombre = HotelSeleccionado.Nombre,
                        HabitacionNombre = TipoSeleccionado.Habitacion.Nombre
                    };
            }
            await Navegacion.VolverAsync();
            if (aPagar != null)
                await Navegacion.AbrirAsync(new PagoPage { BindingContext = new PagoViewModel(aPagar) });
        });
    }
}
