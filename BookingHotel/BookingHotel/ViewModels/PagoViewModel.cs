using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Models;
using BookingHotel.Services;
using Xamarin.Forms;

namespace BookingHotel.ViewModels
{
    // Pago de una reserva (pago completo del saldo pendiente).
    // Es una simulación: no hay cobro real ni pasarela de pago; solo se valida la tarjeta
    // y se registra el pago en la reserva (sin guardar el número completo, el vencimiento ni el CVV).
    public class PagoViewModel : BaseViewModel
    {
        const string MetodoTarjeta = "Tarjeta de crédito/débito";
        const string MetodoTransferencia = "Transferencia bancaria";

        readonly ReservaItem item;
        string metodo = MetodoTarjeta, titular, numero, vence, cvv, referencia;

        public List<string> Metodos { get; } = new List<string> { MetodoTarjeta, MetodoTransferencia };

        public string Metodo
        {
            get => metodo;
            set
            {
                if (!SetProperty(ref metodo, value)) return;
                OnPropertyChanged(nameof(EsTarjeta));
                OnPropertyChanged(nameof(EsTransferencia));
            }
        }

        public bool EsTarjeta => metodo == MetodoTarjeta;
        public bool EsTransferencia => metodo == MetodoTransferencia;

        public string Titular { get => titular; set => SetProperty(ref titular, value); }
        public string Numero { get => numero; set => SetProperty(ref numero, value); }
        public string Vence { get => vence; set => SetProperty(ref vence, value); }
        public string Cvv { get => cvv; set => SetProperty(ref cvv, value); }
        public string Referencia { get => referencia; set => SetProperty(ref referencia, value); }

        public string Encabezado => item.Encabezado;
        public string Fechas => item.Fechas;
        public string Monto => "$" + item.Saldo.ToString("N2");
        public string TextoBoton => "PAGAR " + Monto;

        public ICommand PagarCommand { get; }
        public ICommand CancelarCommand { get; }

        public PagoViewModel(ReservaItem item)
        {
            this.item = item;
            Titulo = "Pagar reserva";
            PagarCommand = new AsyncCommand(() => PagarAsync());
            CancelarCommand = new AsyncCommand(() => Navegacion.VolverAsync());
        }

        string Validar()
        {
            if (EsTarjeta)
            {
                var digitos = ValidadorTarjeta.SoloDigitos(Numero);
                if (string.IsNullOrWhiteSpace(Titular)) return "Escriba el nombre que aparece en la tarjeta.";
                if (!ValidadorTarjeta.NumeroValido(digitos)) return "El número de tarjeta no es válido.";
                if (!ValidadorTarjeta.VencimientoValido(Vence)) return "La fecha de vencimiento no es válida o la tarjeta está vencida (use MM/AA).";
                if (!ValidadorTarjeta.CvvValido(Cvv, digitos)) return "El código de seguridad (CVV) no es válido.";
                return null;
            }
            return (Referencia ?? "").Trim().Length < 6
                ? "Escriba el número de referencia de la transferencia (mínimo 6 caracteres)." : null;
        }

        Task PagarAsync() => EjecutarAsync(async () =>
        {
            var error = Validar();
            if (error != null) { await Dialogos.AlertaAsync("Revise los datos", error); return; }

            var digitos = ValidadorTarjeta.SoloDigitos(Numero);
            await Task.Delay(1500);   // simula el procesamiento del pago

            // Tarjeta de prueba para demostrar un rechazo: cualquier número que termine en 0002
            if (EsTarjeta && digitos.EndsWith("0002"))
            {
                await Dialogos.AlertaAsync("Pago rechazado", "El banco rechazó la tarjeta. Pruebe con otra.");
                return;
            }

            // Se vuelve a leer la reserva, por si cambió mientras se llenaba el formulario
            var reserva = await Datos.Reservas.ObtenerAsync(item.Reserva.IdReserva.ToString());
            if (reserva == null)
            {
                await Dialogos.AlertaAsync("Pago", "La reserva ya no existe.");
                await Navegacion.VolverAsync();
                return;
            }
            if (reserva.IsPagado)
            {
                await Dialogos.AlertaAsync("Pago", "Esta reserva ya está pagada.");
                MessagingCenter.Send(this, "PagoRealizado");
                await Navegacion.VolverAsync();
                return;
            }

            // El pago queda registrado dentro de la propia reserva (nodo "reserva")
            reserva.IsPagado = true;
            reserva.MetodoPago = EsTarjeta ? "Tarjeta" : "Transferencia";
            reserva.ReferenciaPago = EsTarjeta ? "**** " + digitos.Substring(digitos.Length - 4) : Referencia.Trim();
            reserva.FechaPago = System.DateTime.UtcNow.ToString("o");
            await Datos.Reservas.GuardarAsync(reserva);

            MessagingCenter.Send(this, "PagoRealizado");
            await Dialogos.AlertaAsync("¡Pago exitoso!",
                "Comprobante: reserva #" + reserva.IdReserva + "\n" + item.Encabezado
                + "\nMonto: $" + reserva.Precio.ToString("N2")
                + "\n" + (EsTarjeta ? "Tarjeta terminada en " + digitos.Substring(digitos.Length - 4)
                                    : "Transferencia ref. " + reserva.ReferenciaPago));
            await Navegacion.VolverAsync();
        });
    }
}
