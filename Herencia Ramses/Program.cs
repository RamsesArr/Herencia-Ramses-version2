using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia_Ramses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("1. Agregar celular");
                Console.WriteLine("2. Consultar celulares");
                Console.WriteLine("3. Eliminar celular");
                Console.WriteLine("4. Actualizar celular");
                Console.WriteLine("5. Exportar a Excel");
                Console.WriteLine("6. Contar celulares");
                Console.WriteLine("7. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        acciones.AgregarCelular();
                        break;
                    case "2":
                        acciones.ConsultarCelulares();
                        break;
                    case "3":
                        Console.Write("Ingrese el modelo del celular a eliminar: ");
                        string modeloEliminar = Console.ReadLine();
                        acciones.EliminarCelular(modeloEliminar);
                        break;
                    case "4":
                        Console.Write("Ingrese el modelo del celular a actualizar: ");
                        string modeloActualizar = Console.ReadLine();
                        acciones.ActualizarCelular(modeloActualizar);
                        break;
                    case "5":
                        acciones.ExportarExel();
                        break;
                    case "6":
                        int cantidad = acciones.ContarCelulares();
                        Console.WriteLine($"Cantidad de celulares registrados: {cantidad}");
                        break;
                    case "7":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }
    }
}
