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
    // Fila de la lista: la reserva con los nombres del hotel, la habitación y el cliente
    public class ReservaItem
    {
        public Reserva Reserva { get; set; }
        public string HotelNombre { get; set; }
        public string HabitacionNombre { get; set; }
        public string ClienteNombre { get; set; }

        public string Encabezado => HotelNombre + " — " + HabitacionNombre;
        public string Fechas => Reserva.Inicio.ToString("dd/MM/yyyy") + "  →  " + Reserva.Fin.ToString("dd/MM/yyyy")
                                + "  (" + Reserva.Noches + (Reserva.Noches == 1 ? " noche)" : " noches)");
        public string Detalle => Reserva.Cantidad + (Reserva.Cantidad == 1 ? " habitación · " : " habitaciones · ")
                                 + Reserva.Ocupacion + (Reserva.Ocupacion == 1 ? " persona" : " personas");
        public string Total => "Total: $" + Reserva.Precio.ToString("N2");
        public string Tomador => "A nombre de: " + Reserva.NombreTomador;
        public string Cliente => "Cliente: " + ClienteNombre;

        // Pago: viene en la propia reserva
        public bool EstaPagada => Reserva.IsPagado;
        public bool Pendiente => !Reserva.IsPagado;
        public double Pagado => Reserva.IsPagado ? Reserva.Precio : 0;
        public double Saldo => Reserva.IsPagado ? 0 : Reserva.Precio;
        public string EstadoPago => EstaPagada ? "Pagada" : "Pago pendiente";
    }

    // Administrador: todas las reservas. Cliente: solo las suyas ("Mis reservas").
    public class ReservasViewModel : BaseViewModel
    {
        List<ReservaItem> todas = new List<ReservaItem>();
        string filtro;
        bool cargado;

        public bool EsAdmin => Sesion.EsAdmin;

        public ObservableCollection<ReservaItem> Reservas { get; } = new ObservableCollection<ReservaItem>();

        public string Filtro
        {
            get => filtro;
            set { if (SetProperty(ref filtro, value)) Aplicar(); }
        }

        public bool SinResultados => cargado && Reservas.Count == 0;

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand PagarCommand { get; }

        public ReservasViewModel()
        {
            Titulo = Sesion.EsAdmin ? "Reservas" : "Mis reservas";
            NuevoCommand = new AsyncCommand(() => Navegacion.AbrirAsync(
                new ReservaFormPage { BindingContext = new ReservaFormViewModel(null) }));
            EditarCommand = new AsyncCommand(p => EditarAsync(p as ReservaItem));
            EliminarCommand = new AsyncCommand(p => EliminarAsync(p as ReservaItem));
            PagarCommand = new AsyncCommand(p => Navegacion.AbrirAsync(
                new PagoPage { BindingContext = new PagoViewModel((ReservaItem)p) }));

            MessagingCenter.Subscribe<ReservaFormViewModel>(this, "ReservaGuardada", async _ => await CargarAsync());
            MessagingCenter.Subscribe<PagoViewModel>(this, "PagoRealizado", async _ => await CargarAsync());
            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            var reservas = await Datos.Reservas.ListarAsync();
            if (!EsAdmin) reservas = reservas.Where(r => r.ClienteId == Sesion.Actual.IdUsuario).ToList();

            var hoteles = (await Datos.Hoteles.ListarAsync()).ToDictionary(h => h.IdHotel, h => h.Nombre);
            var habitaciones = (await Datos.Habitaciones.ListarAsync()).ToDictionary(h => h.IdHabitacion, h => h.Nombre);
            var usuarios = EsAdmin ? await Datos.Usuarios.ListarAsync() : new List<Usuario> { Sesion.Actual };
            var clientes = usuarios.GroupBy(u => u.IdUsuario).ToDictionary(g => g.Key, g => g.First().NombreUsuario);

            todas = reservas.Select(r => new ReservaItem
            {
                Reserva = r,
                HotelNombre = hoteles.ContainsKey(r.HotelId) ? hoteles[r.HotelId] : "Hotel #" + r.HotelId,
                HabitacionNombre = habitaciones.ContainsKey(r.HabitacionId) ? habitaciones[r.HabitacionId] : "Habitación #" + r.HabitacionId,
                ClienteNombre = clientes.ContainsKey(r.ClienteId) ? clientes[r.ClienteId] : "#" + r.ClienteId
            }).OrderByDescending(i => i.Reserva.FechaInicio).ToList();

            cargado = true;
            Aplicar();
        });

        void Aplicar()
        {
            var f = (Filtro ?? "").Trim().ToLowerInvariant();
            var lista = todas.Where(i => f == ""
                || (i.HotelNombre ?? "").ToLowerInvariant().Contains(f)
                || (i.ClienteNombre ?? "").ToLowerInvariant().Contains(f)
                || (i.Reserva.NombreTomador ?? "").ToLowerInvariant().Contains(f));

            Reservas.Clear();
            foreach (var i in lista) Reservas.Add(i);
            OnPropertyChanged(nameof(SinResultados));
        }

        async Task EditarAsync(ReservaItem item)
        {
            if (item == null) return;
            if (item.EstaPagada)
            {
                await Dialogos.AlertaAsync("Reserva pagada", "Una reserva pagada no se puede modificar.");
                return;
            }
            await Navegacion.AbrirAsync(new ReservaFormPage { BindingContext = new ReservaFormViewModel(item.Reserva) });
        }

        Task EliminarAsync(ReservaItem item) => EjecutarAsync(async () =>
        {
            if (item == null) return;
            if (item.EstaPagada && !EsAdmin)
            {
                await Dialogos.AlertaAsync("Reserva pagada", "Esta reserva ya está pagada. Comuníquese con el hotel para cancelarla.");
                return;
            }
            var pregunta = EsAdmin ? "¿Eliminar esta reserva?" : "¿Cancelar esta reserva?";
            if (!await Dialogos.ConfirmarAsync("Reserva", pregunta + "\n" + item.Encabezado + "\n" + item.Fechas)) return;

            await Datos.Reservas.EliminarAsync(item.Reserva);
            todas.Remove(item);
            Aplicar();
        });
    }
}
