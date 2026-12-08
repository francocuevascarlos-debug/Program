using Xamarin.Forms;

namespace BookingHotel.Views
{
    // MVVM: la vista no tiene lógica; el BindingContext se asigna al crearla (desde el ViewModel de la lista)
    public partial class TipoHabitacionFormPage : ContentPage
    {
        public TipoHabitacionFormPage()
        {
            InitializeComponent();
        }
    }
}
