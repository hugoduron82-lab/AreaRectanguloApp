using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AreaRectanguloApp.Models;

namespace AreaRectanguloApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private Rectangulo rectangulo;
        
        [ObservableProperty]
        private string baseTexto;
        
        [ObservableProperty]
        private string alturaTexto;
        
        [ObservableProperty]
        private string resultado;
        
        public MainViewModel()
        {
            Rectangulo = new Rectangulo();
            BaseTexto = "0";
            AlturaTexto = "0";
            Resultado = "Área: 0";
        }
        
        [RelayCommand]
        private void CalcularArea()
        {
            // Validar y convertir los valores
            if (double.TryParse(BaseTexto, out double baseValue) && 
                double.TryParse(AlturaTexto, out double alturaValue))
            {
                Rectangulo.Base = baseValue;
                Rectangulo.Altura = alturaValue;
                Rectangulo.CalcularArea();
                
                Resultado = $"Área: {Rectangulo.Area:F2}";
            }
            else
            {
                Resultado = "Error: Ingrese valores numéricos válidos";
            }
        }
        
        [RelayCommand]
        private void Limpiar()
        {
            BaseTexto = "0";
            AlturaTexto = "0";
            Resultado = "Área: 0";
        }
    }
}