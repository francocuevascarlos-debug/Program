using System.Threading.Tasks;
using Xamarin.Forms;

namespace BookingHotel.Services
{
    // Mensajes al usuario, para que los ViewModels no toquen las vistas
    public static class Dialogos
    {
        public static Task AlertaAsync(string titulo, string mensaje) =>
            Application.Current.MainPage.DisplayAlert(titulo, mensaje, "OK");

        public static Task<bool> ConfirmarAsync(string titulo, string mensaje,
                                                string si = "Sí", string no = "No") =>
            Application.Current.MainPage.DisplayAlert(titulo, mensaje, si, no);
    }
}
