using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using BookingHotel.Views;

namespace BookingHotel.ViewModels
{
    // Tarjeta del catálogo: el hotel con su precio mínimo por noche
    public class HotelCatalogoItem
    {
        public Hotel Hotel { get; set; }
        public double? PrecioDesde { get; set; }     // null = el hotel aún no tiene habitaciones

        public string Nombre => Hotel.Nombre;
        public string Foto => Hotel.Foto;
        public string Estrellas => Hotel.Estrellas;
        public string Ubicacion => Hotel.Ubicacion;
        public bool TieneHabitaciones => PrecioDesde.HasValue;
        public string Precio => PrecioDesde.HasValue
            ? "Desde $" + PrecioDesde.Value.ToString("N2") + " por noche"
            : "Sin habitaciones disponibles";
    }

    // Catálogo para reservar: el usuario elige un hotel y pasa al formulario con el hotel ya seleccionado
    public class CatalogoHotelesViewModel : BaseViewModel
    {
        List<HotelCatalogoItem> todos = new List<HotelCatalogoItem>();
        string filtro;
        bool cargado;

        public ObservableCollection<HotelCatalogoItem> Hoteles { get; } = new ObservableCollection<HotelCatalogoItem>();

        public string Filtro
        {
            get => filtro;
            set { if (SetProperty(ref filtro, value)) Aplicar(); }
        }

        public bool SinResultados => cargado && Hoteles.Count == 0;

        public ICommand ReservarCommand { get; }

        public CatalogoHotelesViewModel()
        {
            Titulo = "Reservar hotel";
            ReservarCommand = new AsyncCommand(p => Navegacion.AbrirAsync(
                new ReservaFormPage { BindingContext = new ReservaFormViewModel(null, ((HotelCatalogoItem)p).Hotel) }));
            _ = CargarAsync();
        }

        Task CargarAsync() => EjecutarAsync(async () =>
        {
            var hoteles = await Datos.Hoteles.ListarAsync();
            var tipos = await Datos.TiposHabitacion.ListarAsync();

            todos = hoteles.OrderBy(h => h.Nombre).Select(h =>
            {
                var suyos = tipos.Where(t => t.HotelId == h.IdHotel && t.NumHabitaciones > 0).ToList();
                return new HotelCatalogoItem
                {
                    Hotel = h,
                    PrecioDesde = suyos.Count == 0 ? (double?)null : suyos.Min(t => t.Precio)
                };
            }).ToList();

            cargado = true;
            Aplicar();
        });

        void Aplicar()
        {
            var f = (Filtro ?? "").Trim().ToLowerInvariant();
            var lista = todos.Where(i => f == ""
                || (i.Hotel.Nombre ?? "").ToLowerInvariant().Contains(f)
                || (i.Hotel.Localidad ?? "").ToLowerInvariant().Contains(f)
                || (i.Hotel.Provincia ?? "").ToLowerInvariant().Contains(f));

            Hoteles.Clear();
            foreach (var i in lista) Hoteles.Add(i);
            OnPropertyChanged(nameof(SinResultados));
        }
    }
}
