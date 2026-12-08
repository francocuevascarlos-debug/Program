using BookingHotel.Services;
using BookingHotel.Views;
using Xamarin.Forms;

namespace BookingHotel
{
    public partial class App : Application
    {
        public static FirebaseService Firebase = new FirebaseService();

        public App()
        {
            InitializeComponent();
            MainPage = new StartPage();
        }
    }
}
