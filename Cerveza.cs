namespace CrudCerveza
{
    public class Cervezas
    {
        public string Nombre { get; set; }
        public string Estilo { get; set; }
        public double Alcohol { get; set; }

        public Cervezas()
        {
            this.Nombre = "";
            this.Estilo = "";
            this.Alcohol = 0;
        }

        public Cervezas(string nombre, string estilo, double alcohol)
        {
            this.Nombre = nombre;
            this.Estilo = estilo;
            this.Alcohol = alcohol;
        }
    }
}
