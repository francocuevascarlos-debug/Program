using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BookingHotel.Services;

namespace BookingHotel.ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T campo, T valor, [CallerMemberName] string nombre = null)
        {
            if (Equals(campo, valor)) return false;
            campo = valor;
            OnPropertyChanged(nombre);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string nombre = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));

        string titulo;
        public string Titulo { get => titulo; set => SetProperty(ref titulo, value); }

        bool estaOcupado;
        public bool EstaOcupado
        {
            get => estaOcupado;
            set { if (SetProperty(ref estaOcupado, value)) OnPropertyChanged(nameof(NoEstaOcupado)); }
        }
        public bool NoEstaOcupado => !estaOcupado;

        // Ejecuta una acción mostrando el indicador de carga y avisando de cualquier error
        protected async Task EjecutarAsync(Func<Task> accion)
        {
            if (EstaOcupado) return;
            try
            {
                EstaOcupado = true;
                await accion();
            }
            catch (Exception ex)
            {
                await Dialogos.AlertaAsync("Error", ex.Message);
            }
            finally
            {
                EstaOcupado = false;
            }
        }
    }
}
