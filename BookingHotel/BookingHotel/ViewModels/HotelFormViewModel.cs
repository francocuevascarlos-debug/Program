using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Formulario para crear o editar un hotel (hotel == null => nuevo)
    public class HotelFormViewModel : BaseViewModel
    {
        readonly Hotel original;
        string nombre, descripcion, domicilio, localidad, provincia, codPostal, telefono;
        int categoria;
        Administrador administradorSeleccionado;

        public List<int> Categorias { get; } = new List<int> { 1, 2, 3, 4, 5 };
        public ObservableCollection<Administrador> Administradores { get; } = new ObservableCollection<Administrador>();

        public string Nombre { get => nombre; set => SetProperty(ref nombre, value); }
        public string Descripcion { get => descripcion; set => SetProperty(ref descripcion, value); }
        public int Categoria { get => categoria; set => SetProperty(ref categoria, value); }
        public string Domicilio { get => domicilio; set => SetProperty(ref domicilio, value); }
        public string Localidad { get => localidad; set => SetProperty(ref localidad, value); }
        public string Provincia { get => provincia; set => SetProperty(ref provincia, value); }
        public string CodPostal { get => codPostal; set => SetProperty(ref codPostal, value); }
        public string Telefono { get => telefono; set => SetProperty(ref telefono, value); }
        public Administrador AdministradorSeleccionado
        {
            get => administradorSeleccionado;
            set => SetProperty(ref administradorSeleccionado, value);
        }

        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public HotelFormViewModel(Hotel hotel)
        {
            original = hotel;
            Titulo = hotel == null ? "Nuevo hotel" : "Editar hotel";

            if (hotel != null)
            {
                Nombre = hotel.Nombre;
                Descripcion = hotel.Descripcion;
                Categoria = hotel.Categoria;
                Domicilio = hotel.Domicilio;
                Localidad = hotel.Localidad;
                Provincia = hotel.Provincia;
                CodPostal = hotel.CodPostal;
                Telefono = hotel.Telefono;
            }

            GuardarCommand = new AsyncCommand(() => GuardarAsync());
            CancelarCommand = new AsyncCommand(() => Navegacion.VolverAsync());
            _ = CargarAdministradoresAsync();
        }

        Task CargarAdministradoresAsync() => EjecutarAsync(async () =>
        {
            var lista = await Datos.Administradores.ListarAsync();
            foreach (var a in lista
                .Where(a => a.IsActive || (original != null && a.AdministradorId == original.AdministradorId))
                .OrderBy(a => a.Nombre))
                Administradores.Add(a);

            if (original != null)
                AdministradorSeleccionado = Administradores.FirstOrDefault(a => a.AdministradorId == original.AdministradorId);
        });

        Task GuardarAsync() => EjecutarAsync(async () =>
        {
            var error = string.IsNullOrWhiteSpace(Nombre) ? "Escriba el nombre del hotel."
                      : Categoria < 1 || Categoria > 5 ? "Elija la categoría (1 a 5 estrellas)."
                      : string.IsNullOrWhiteSpace(Domicilio) ? "Escriba el domicilio."
                      : string.IsNullOrWhiteSpace(Localidad) ? "Escriba la localidad."
                      : string.IsNullOrWhiteSpace(Provincia) ? "Escriba la provincia."
                      : string.IsNullOrWhiteSpace(CodPostal) ? "Escriba el código postal."
                      : string.IsNullOrWhiteSpace(Telefono) ? "Escriba el teléfono."
                      : AdministradorSeleccionado == null ? "Elija el administrador del hotel."
                      : null;
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }

            long id;
            if (original != null) id = original.IdHotel;
            else
            {
                var existentes = await Datos.Hoteles.ListarAsync();
                id = existentes.Count == 0 ? 1 : existentes.Max(h => h.IdHotel) + 1;
            }

            var hotel = new Hotel
            {
                IdHotel = id,
                Nombre = Nombre.Trim(),
                Descripcion = (Descripcion ?? "").Trim(),
                Categoria = (byte)Categoria,
                Domicilio = Domicilio.Trim(),
                Localidad = Localidad.Trim(),
                Provincia = Provincia.Trim(),
                CodPostal = CodPostal.Trim(),
                Telefono = Telefono.Trim(),
                AdministradorId = AdministradorSeleccionado.AdministradorId
            };

            await Datos.Hoteles.GuardarAsync(hotel);
            MessagingCenter.Send(this, "HotelGuardado");
            await Navegacion.VolverAsync();
        });
    }
}
