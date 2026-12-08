using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Services;

namespace BookingHotel.ViewModels
{
    // Copia de seguridad de los 6 nodos de Firebase en un archivo JSON (solo administrador)
    public class BackupViewModel : BaseViewModel
    {
        string estado = "Genera un archivo JSON con todos los datos del sistema y compártelo o guárdalo donde prefieras.";

        public string Estado { get => estado; set => SetProperty(ref estado, value); }
        public ObservableCollection<string> Detalle { get; } = new ObservableCollection<string>();
        public bool HayDetalle => Detalle.Count > 0;

        public ICommand RespaldarCommand { get; }

        public BackupViewModel()
        {
            Titulo = "Copia de seguridad";
            RespaldarCommand = new AsyncCommand(() => RespaldarAsync());
        }

        Task RespaldarAsync() => EjecutarAsync(async () =>
        {
            if (!Sesion.EsAdmin)
            {
                await Dialogos.AlertaAsync("Copia de seguridad", "Solo un administrador puede generar la copia de seguridad.");
                return;
            }

            Estado = "Leyendo datos de Firebase...";
            var r = await Respaldo.GenerarAsync(Sesion.Actual.Correo);

            Detalle.Clear();
            foreach (var linea in r.Resumen) Detalle.Add(linea);
            OnPropertyChanged(nameof(HayDetalle));

            var archivo = "reservashotel_backup_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".json";
            await Exportador.CompartirAsync(archivo, r.Json, "Copia de seguridad ReservasHotel");

            Estado = "Última copia: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "  ·  " + r.Total + " registros";
        });
    }
}
