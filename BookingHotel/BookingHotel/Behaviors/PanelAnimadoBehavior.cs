using System.Threading.Tasks;
using Xamarin.Forms;

namespace BookingHotel.Behaviors
{
    // Muestra u oculta un panel con fundido + desplazamiento + ligera rotación.
    // Se enlaza a una propiedad bool del ViewModel: Visible="{Binding MostrarLogin}".
    // Desde = -1 (el panel entra/sale por la izquierda) o 1 (por la derecha).
    public class PanelAnimadoBehavior : BehaviorBase<VisualElement>
    {
        public static readonly BindableProperty VisibleProperty =
            BindableProperty.Create(nameof(Visible), typeof(bool), typeof(PanelAnimadoBehavior), false,
                propertyChanged: (b, o, n) => ((PanelAnimadoBehavior)b).Alternar((bool)n));
        public static readonly BindableProperty DesdeProperty =
            BindableProperty.Create(nameof(Desde), typeof(double), typeof(PanelAnimadoBehavior), 1.0);
        public static readonly BindableProperty DuracionProperty =
            BindableProperty.Create(nameof(Duracion), typeof(int), typeof(PanelAnimadoBehavior), 350);

        public bool Visible { get => (bool)GetValue(VisibleProperty); set => SetValue(VisibleProperty, value); }
        public double Desde { get => (double)GetValue(DesdeProperty); set => SetValue(DesdeProperty, value); }
        public int Duracion { get => (int)GetValue(DuracionProperty); set => SetValue(DuracionProperty, value); }

        int version;   // evita que una animación vieja pise a una nueva si se alterna rápido

        protected override void OnAttachedTo(VisualElement bindable)
        {
            bindable.IsVisible = Visible;
            bindable.Opacity = Visible ? 1 : 0;
            base.OnAttachedTo(bindable);
        }

        async void Alternar(bool mostrar)
        {
            var el = Asociado;
            if (el == null) return;

            int mia = ++version;
            ViewExtensions.CancelAnimations(el);

            uint d = (uint)Duracion;
            double lado = Desde * 50;
            double giro = Desde * 4;

            if (mostrar)
            {
                el.Opacity = 0;
                el.TranslationX = lado;
                el.Rotation = giro;
                await Task.Delay(120);                 // deja salir primero al otro panel
                if (mia != version) return;
                el.IsVisible = true;
                await Task.WhenAll(
                    el.FadeTo(1, d, Easing.CubicOut),
                    el.TranslateTo(0, 0, d, Easing.CubicOut),
                    el.RotateTo(0, d, Easing.CubicOut));
            }
            else
            {
                uint rapido = d * 2 / 3;
                await Task.WhenAll(
                    el.FadeTo(0, rapido, Easing.CubicIn),
                    el.TranslateTo(lado, 0, rapido, Easing.CubicIn),
                    el.RotateTo(giro, rapido, Easing.CubicIn));
                if (mia == version) el.IsVisible = false;
            }
        }
    }
}
