using System;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace BookingHotel.Behaviors
{
    // Animación de entrada: el elemento aparece con fundido (opacidad), desplazamiento y escalado.
    // Se usa solo desde XAML, así la vista no necesita código en el Code-Behind.
    public class EntradaBehavior : BehaviorBase<VisualElement>
    {
        public static readonly BindableProperty RetrasoProperty =
            BindableProperty.Create(nameof(Retraso), typeof(int), typeof(EntradaBehavior), 0);
        public static readonly BindableProperty DuracionProperty =
            BindableProperty.Create(nameof(Duracion), typeof(int), typeof(EntradaBehavior), 700);
        public static readonly BindableProperty DesplazamientoProperty =
            BindableProperty.Create(nameof(Desplazamiento), typeof(double), typeof(EntradaBehavior), 40.0);
        public static readonly BindableProperty EscalaInicialProperty =
            BindableProperty.Create(nameof(EscalaInicial), typeof(double), typeof(EntradaBehavior), 0.85);
        public static readonly BindableProperty ReboteProperty =
            BindableProperty.Create(nameof(Rebote), typeof(bool), typeof(EntradaBehavior), false);

        public int Retraso { get => (int)GetValue(RetrasoProperty); set => SetValue(RetrasoProperty, value); }          // ms antes de empezar
        public int Duracion { get => (int)GetValue(DuracionProperty); set => SetValue(DuracionProperty, value); }       // ms
        public double Desplazamiento { get => (double)GetValue(DesplazamientoProperty); set => SetValue(DesplazamientoProperty, value); } // eje Y inicial
        public double EscalaInicial { get => (double)GetValue(EscalaInicialProperty); set => SetValue(EscalaInicialProperty, value); }
        public bool Rebote { get => (bool)GetValue(ReboteProperty); set => SetValue(ReboteProperty, value); }

        bool ejecutado;

        protected override void OnAttachedTo(VisualElement bindable)
        {
            base.OnAttachedTo(bindable);
            bindable.Opacity = 0;
            bindable.TranslationY = Desplazamiento;
            bindable.Scale = EscalaInicial;
            bindable.SizeChanged += AlCambiarTamano;   // arranca cuando el elemento ya tiene tamaño
        }

        protected override void OnDetachingFrom(VisualElement bindable)
        {
            bindable.SizeChanged -= AlCambiarTamano;
            base.OnDetachingFrom(bindable);
        }

        async void AlCambiarTamano(object sender, EventArgs e)
        {
            var el = (VisualElement)sender;
            if (ejecutado || el.Width <= 0) return;
            ejecutado = true;
            el.SizeChanged -= AlCambiarTamano;

            if (Retraso > 0) await Task.Delay(Retraso);

            uint d = (uint)Duracion;
            var suave = Rebote ? Easing.SpringOut : Easing.CubicOut;
            await Task.WhenAll(
                el.FadeTo(1, d, Easing.CubicOut),
                el.TranslateTo(0, 0, d, suave),
                el.ScaleTo(1, d, suave));
        }
    }
}
