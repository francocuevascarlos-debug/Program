using Xamarin.Forms;

namespace BookingHotel.Views
{
    // MVVM: la vista no tiene lógica; el BindingContext se asigna al crearla (desde el ViewModel de la lista)
    public partial class AdministradorFormPage : ContentPage
    {
        public AdministradorFormPage()
        {
            InitializeComponent();
        }
    }
}
