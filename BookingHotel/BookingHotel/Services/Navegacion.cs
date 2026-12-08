using System.Threading.Tasks;
using Xamarin.Forms;

namespace BookingHotel.Services
{
    // Navegación desde los ViewModels
    public static class Navegacion
    {
        public static void CambiarRaiz(Page pagina) => Application.Current.MainPage = pagina;

        public static Task AbrirAsync(Page pagina) =>
            Application.Current.MainPage.Navigation.PushAsync(pagina);

        public static Task VolverAsync() =>
            Application.Current.MainPage.Navigation.PopAsync();

        public static Task IrAAsync(string ruta) => Shell.Current.GoToAsync(ruta);
    }
}
