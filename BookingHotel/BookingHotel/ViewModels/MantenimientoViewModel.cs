using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Services;
using BookingHotel.Views;

namespace BookingHotel.ViewModels
{
    public class OpcionMantenimiento
    {
        public string Clave { get; set; }
        public string Texto { get; set; }
        public string Detalle { get; set; }
        public string Icono { get; set; }
    }

    // Lista de los 6 mantenimientos
    public class MantenimientoViewModel : BaseViewModel
    {
        public List<OpcionMantenimiento> Opciones { get; } = new List<OpcionMantenimiento>
        {
            new OpcionMantenimiento { Clave = "usuarios",       Texto = "Usuarios",              Detalle = "Cuentas de clientes y administradores", Icono = "ic_user" },
            new OpcionMantenimiento { Clave = "administradores", Texto = "Administradores",      Detalle = "Responsables de los hoteles",           Icono = "ic_admin" },
            new OpcionMantenimiento { Clave = "hoteles",        Texto = "Hoteles",               Detalle = "Datos, categoría y ubicación",          Icono = "ic_hotel_azul" },
            new OpcionMantenimiento { Clave = "habitaciones",   Texto = "Habitaciones",          Detalle = "Catálogo: sencilla, doble, suite...",   Icono = "ic_bed" },
            new OpcionMantenimiento { Clave = "tipos",          Texto = "Tipo de habitación",    Detalle = "Precio y cantidad por hotel",           Icono = "ic_list" },
            new OpcionMantenimiento { Clave = "reservas",       Texto = "Reservas",              Detalle = "Gestión de reservas",                   Icono = "ic_calendar" }
        };

        public ICommand AbrirCommand { get; }

        public MantenimientoViewModel()
        {
            Titulo = "Mantenimiento";
            AbrirCommand = new AsyncCommand(p => AbrirAsync(p as string));
        }

        async Task AbrirAsync(string clave)
        {
            switch (clave)
            {
                case "usuarios":
                    await Navegacion.AbrirAsync(new UsuariosPage());
                    break;
                case "administradores":
                    await Navegacion.AbrirAsync(new AdministradoresPage());
                    break;
                case "hoteles":
                    await Navegacion.AbrirAsync(new HotelesPage());
                    break;
                case "habitaciones":
                    await Navegacion.AbrirAsync(new HabitacionesPage());
                    break;
                case "tipos":
                    await Navegacion.AbrirAsync(new TiposHabitacionPage());
                    break;
                case "reservas":
                    await Navegacion.AbrirAsync(new ReservasPage());
                    break;
                default:
                    await Dialogos.AlertaAsync("Próximamente", "Esta pantalla se desarrolla en el siguiente paso.");
                    break;
            }
        }
    }
}
