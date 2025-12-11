using System;

namespace AreaRectanguloApp.Models
{
    public class Rectangulo
    {
        public double Base { get; set; }
        public double Altura { get; set; }
        public double Area { get; set; }
        
        public Rectangulo()
        {
            Base = 0;
            Altura = 0;
            Area = 0;
        }
        
        public void CalcularArea()
        {
            Area = Base * Altura;
        }
    }
}