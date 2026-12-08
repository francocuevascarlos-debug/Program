using Xamarin.Forms;

namespace BookingHotel.Views
{
    // MVVM: la vista no tiene lógica; el BindingContext se asigna al crearla (desde HotelesViewModel)
    public partial class HotelFormPage : ContentPage
    {
        public HotelFormPage()
        {
            InitializeComponent();
        }
    }
}
