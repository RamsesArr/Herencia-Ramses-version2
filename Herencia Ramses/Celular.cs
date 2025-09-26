namespace Herencia_Ramses
{
    public class Celular : Electronica
    {
        public Celular() : base()
        { }
        public Celular(string marca, string modelo, int anio, double precio, string sistemaOperativo, int camaras)
            : base(marca, modelo, anio, precio)
        {
            SistemaOperativo = sistemaOperativo;
            Camaras = camaras;
        }

        public string SistemaOperativo { get; set; }
        public int Camaras { get; set; }
    }
}