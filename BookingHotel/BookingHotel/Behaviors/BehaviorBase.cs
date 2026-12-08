using System;
using Xamarin.Forms;

namespace BookingHotel.Behaviors
{
    // Base para behaviors: permite usar {Binding ...} dentro del behavior
    public class BehaviorBase<T> : Behavior<T> where T : BindableObject
    {
        protected T Asociado { get; private set; }

        protected override void OnAttachedTo(T bindable)
        {
            base.OnAttachedTo(bindable);
            Asociado = bindable;
            BindingContext = bindable.BindingContext;
            bindable.BindingContextChanged += AlCambiarContexto;
        }

        protected override void OnDetachingFrom(T bindable)
        {
            bindable.BindingContextChanged -= AlCambiarContexto;
            Asociado = null;
            base.OnDetachingFrom(bindable);
        }

        void AlCambiarContexto(object sender, EventArgs e) => OnBindingContextChanged();

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            if (Asociado != null) BindingContext = Asociado.BindingContext;
        }
    }
}
