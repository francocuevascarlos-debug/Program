using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;

namespace BookingHotel.ViewModels
{
    // Opción del filtro de hotel (Id = 0 significa "todos")
    public class OpcionHotel
    {
        public long Id { get; set; }
        public string Nombre { get; set; }
    }

    // Reporte de reservas con filtros por hotel, rango de fechas y cliente.
    // Administrador: todas las reservas. Cliente: solo las suyas.
    public class ReportesViewModel : BaseViewModel
    {
        List<ReservaItem> todas = new List<ReservaItem>();
        bool cargado;

        OpcionHotel hotelSeleccionado;
        bool usarFechas;
        DateTime desde, hasta;
        string cliente, resumen, aviso, estadoPago = "Todas";

        public bool EsAdmin => Sesion.EsAdmin;

        public ObservableCollection<OpcionHotel> Hoteles { get; } = new ObservableCollection<OpcionHotel>();
        public ObservableCollection<ReservaItem> Reservas { get; } = new ObservableCollection<ReservaItem>();

        public OpcionHotel HotelSeleccionado
        {
            get => hotelSeleccionado;
            set { if (SetProperty(ref hotelSeleccionado, value)) Aplicar(); }
        }

        public bool UsarFechas
        {
            get => usarFechas;
            set { if (SetProperty(ref usarFechas, value)) Aplicar(); }
        }

        public DateTime Desde
        {
            get => desde;
            set { if (SetProperty(ref desde, value.Date)) Aplicar(); }
        }

        public DateTime Hasta
        {
            get => hasta;
            set { if (SetProperty(ref hasta, value.Date)) Aplicar(); }
        }

        public List<string> EstadosPago { get; } = new List<string> { "Todas", "Pagadas", "Pendientes" };

        public string EstadoPago
        {
            get => estadoPago;
            set { if (SetProperty(ref estadoPago, value)) Aplicar(); }
        }

        public string Cliente
        {
            get => cliente;
            set { if (SetProperty(ref cliente, value)) Aplicar(); }
        }

        public string Resumen { get => resumen; set => SetProperty(ref resumen, value); }
        public string Aviso { get => aviso; set { if (SetProperty(ref aviso, value)) OnPropertyChanged(nameof(HayAviso)); } }
        public bool HayAviso => !string.IsNullOrEmpty(aviso);
        public bool SinResultados => cargado && Reservas.Count == 0;

        public ICommand LimpiarCommand { get; }
        public ICommand ExportarCommand { get; }

        public ReportesViewModel()
        {
            Titulo = Sesion.EsAdmin ? "Reportes de reservas" : "Mi historial de reservas";

            var hoy = DateTime.Today;
            desde = new DateTime(hoy.Year, hoy.Month, 1);
            hasta = desde.AddMonths(1).AddDays(-1);

            LimpiarCommand = new AsyncCommand(() => { Limpiar(); return Task.CompletedTask; });
            ExportarCommand = new AsyncCommand(() => ExportarAsync());

            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            var reservas = await Datos.Reservas.ListarAsync();
            if (!EsAdmin) reservas = reservas.Where(r => r.ClienteId == Sesion.Actual.IdUsuario).ToList();

            var hoteles = await Datos.Hoteles.ListarAsync();
            var hotelNombres = hoteles.ToDictionary(h => h.IdHotel, h => h.Nombre);
            var habitaciones = (await Datos.Habitaciones.ListarAsync()).ToDictionary(h => h.IdHabitacion, h => h.Nombre);
            var usuarios = EsAdmin ? await Datos.Usuarios.ListarAsync() : new List<Usuario> { Sesion.Actual };
            var clientes = usuarios.GroupBy(u => u.IdUsuario).ToDictionary(g => g.Key, g => g.First().NombreUsuario);

            todas = reservas.Select(r => new ReservaItem
            {
                Reserva = r,
                HotelNombre = hotelNombres.ContainsKey(r.HotelId) ? hotelNombres[r.HotelId] : "Hotel #" + r.HotelId,
                HabitacionNombre = habitaciones.ContainsKey(r.HabitacionId) ? habitaciones[r.HabitacionId] : "Habitación #" + r.HabitacionId,
                ClienteNombre = clientes.ContainsKey(r.ClienteId) ? clientes[r.ClienteId] : "#" + r.ClienteId
            }).OrderByDescending(i => i.Reserva.FechaInicio).ToList();

            Hoteles.Clear();
            Hoteles.Add(new OpcionHotel { Id = 0, Nombre = "Todos los hoteles" });
            foreach (var h in hoteles.OrderBy(h => h.Nombre))
                Hoteles.Add(new OpcionHotel { Id = h.IdHotel, Nombre = h.Nombre });
            HotelSeleccionado = Hoteles[0];

            cargado = true;
            Aplicar();
        });

        // Reservas que cumplen los filtros activos
        IEnumerable<ReservaItem> Filtradas()
        {
            var c = (Cliente ?? "").Trim().ToLowerInvariant();
            return todas.Where(i =>
                (HotelSeleccionado == null || HotelSeleccionado.Id == 0 || i.Reserva.HotelId == HotelSeleccionado.Id)
                // la reserva se cruza con el rango elegido
                && (!UsarFechas || (i.Reserva.Inicio <= Hasta && i.Reserva.Fin >= Desde))
                && (EstadoPago == "Todas" || (EstadoPago == "Pagadas") == i.EstaPagada)
                && (c == "" || (i.ClienteNombre ?? "").ToLowerInvariant().Contains(c)
                            || (i.Reserva.NombreTomador ?? "").ToLowerInvariant().Contains(c)));
        }

        void Aplicar()
        {
            if (!cargado) return;

            if (UsarFechas && Hasta < Desde)
            {
                Aviso = "La fecha final es anterior a la fecha inicial.";
                Reservas.Clear();
                Resumen = "";
                OnPropertyChanged(nameof(SinResultados));
                return;
            }
            Aviso = null;

            var lista = Filtradas().ToList();
            Reservas.Clear();
            foreach (var i in lista) Reservas.Add(i);

            int noches = lista.Sum(i => i.Reserva.Noches);
            double total = lista.Sum(i => i.Reserva.Precio);
            double cobrado = lista.Sum(i => Math.Min(i.Pagado, i.Reserva.Precio));
            Resumen = lista.Count + (lista.Count == 1 ? " reserva" : " reservas")
                      + "  ·  " + noches + (noches == 1 ? " noche" : " noches")
                      + "  ·  Total $" + total.ToString("N2")
                      + "  ·  Pagado $" + cobrado.ToString("N2");
            OnPropertyChanged(nameof(SinResultados));
        }

        void Limpiar()
        {
            usarFechas = false; OnPropertyChanged(nameof(UsarFechas));
            cliente = null; OnPropertyChanged(nameof(Cliente));
            estadoPago = "Todas"; OnPropertyChanged(nameof(EstadoPago));
            hotelSeleccionado = Hoteles.FirstOrDefault(); OnPropertyChanged(nameof(HotelSeleccionado));
            Aplicar();
        }

        // ---------- Exportación (CSV) de lo que se ve en pantalla ----------
        Task ExportarAsync() => EjecutarAsync(async () =>
        {
            if (Reservas.Count == 0)
            {
                await Dialogos.AlertaAsync("Exportar", "No hay reservas para exportar con los filtros actuales.");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("idreserva,hotel,habitacion,cliente,nombretomador,fechainicio,fechafin,noches,cantidad,ocupacion,precio,pagado,estadopago");
            foreach (var i in Reservas)
            {
                var r = i.Reserva;
                sb.AppendLine(string.Join(",", new[]
                {
                    r.IdReserva.ToString(),
                    Csv(i.HotelNombre), Csv(i.HabitacionNombre), Csv(i.ClienteNombre), Csv(r.NombreTomador),
                    r.FechaInicio, r.FechaFin, r.Noches.ToString(),
                    r.Cantidad.ToString(), r.Ocupacion.ToString(),
                    r.Precio.ToString("F2", CultureInfo.InvariantCulture),
                    i.Pagado.ToString("F2", CultureInfo.InvariantCulture),
                    i.EstadoPago
                }));
            }

            var archivo = "reservas_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
            await Exportador.CompartirAsync(archivo, sb.ToString(), "Reporte de reservas");
        });

        // Escapa comas y comillas; evita que Excel interprete un texto como fórmula
        static string Csv(string s)
        {
            s = s ?? "";
            if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
            if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0) s = "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
