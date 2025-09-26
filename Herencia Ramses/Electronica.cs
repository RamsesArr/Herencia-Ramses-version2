namespace Herencia_Ramses
{
    public class Electronica
    {
        public Electronica() { }

        public Electronica(string marca, string modelo, int anio, double precio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
            Precio = precio;
        }

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }
        public double Precio { get; set; }
    }
}