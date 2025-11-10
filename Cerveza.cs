using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudCerveza
{
    public class Cervezas
    {
        public string Nombre { get; set; }

        public string Estilo { get; set; }

        public double Alcohol { get; set; }
        public Cervezas() {
            this.Nombre = "";
            this.Estilo = "";
            this.Alcohol = 0;
        }

        public Cervezas(string Nombre, string Estilo, double Alcohol)
        {
            this.Nombre = Nombre; 
            this.Estilo = Estilo;
            this.Alcohol = Alcohol;
        } 
    }
}
