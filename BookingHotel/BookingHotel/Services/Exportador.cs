using System.IO;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace BookingHotel.Services
{
    // Guarda un texto en un archivo temporal y abre el menú "Compartir" del sistema
    // (Drive, correo, WhatsApp, guardar en archivos...), para que los ViewModels no toquen plataforma.
    public static class Exportador
    {
        public static async Task CompartirAsync(string nombreArchivo, string contenido, string titulo)
        {
            var ruta = Path.Combine(FileSystem.CacheDirectory, nombreArchivo);
            // UTF-8 con BOM: Excel muestra bien las tildes y la ñ
            File.WriteAllText(ruta, contenido, new UTF8Encoding(true));
            await Share.RequestAsync(new ShareFileRequest
            {
                Title = titulo,
                File = new ShareFile(ruta)
            });
        }
    }
}
