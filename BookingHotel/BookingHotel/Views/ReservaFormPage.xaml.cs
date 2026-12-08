using Xamarin.Forms;

namespace BookingHotel.Views
{
    // MVVM: la vista no tiene lógica; el BindingContext se asigna al crearla (desde ReservasViewModel)
    public partial class ReservaFormPage : ContentPage
    {
        public ReservaFormPage()
        {
            InitializeComponent();
        }
    }
}
