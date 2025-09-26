using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia_Ramses
{
    internal class Acciones
    {
        private List<Celular> celular = new List<Celular>();

        public void AgregarCelular()
        {
            Console.WriteLine("¿Cuántas Celulares vas a agregar?");
            int num;
            while (!int.TryParse(Console.ReadLine(), out num) || num <= 0)
            {
                Console.WriteLine("Ingrese un número válido:");
            }
            for (int i = 0; i < num; i++)
            {
                Celular c = new Celular();
                Console.WriteLine("Ingrese la marca del celular:");
                c.Marca = Console.ReadLine();
                Console.WriteLine("Ingrese el modelo del celular:");
                c.Modelo = Console.ReadLine();
                Console.WriteLine("Ingrese el año del celular:");
                c.Anio = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el precio del celular:");
                c.Precio = double.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el sistema operativo del celular:");
                c.SistemaOperativo = Console.ReadLine();
                Console.WriteLine("Ingrese la cantidad de cámaras del celular:");
                c.Camaras = int.Parse(Console.ReadLine());
                celular.Add(new Celular(c.Marca, c.Modelo, c.Anio, c.Precio, c.SistemaOperativo, c.Camaras));
            }   
           
        }

        public void ConsultarCelulares()
        {
            if (celular.Count == 0)
            {
                Console.WriteLine("No hay celulares para mostrar.");
                return;
            }
            foreach (var c in celular)
            {
                Console.WriteLine("--------------------------------------------");
                Console.WriteLine($"Marca: {c.Marca}");
                Console.WriteLine($"Modelo: {c.Modelo}");
                Console.WriteLine($"Año: {c.Anio}");
                Console.WriteLine($"Precio: {c.Precio}");
                Console.WriteLine($"Sistema Opreativo: {c.SistemaOperativo}");
                Console.WriteLine($"Camaras: {c.Camaras}");
                Console.WriteLine("--------------------------------------------");
            }
        }

        public void EliminarCelular(string modelo)
        {
            var cel = celular.FirstOrDefault(x => x.Modelo == modelo);
            if (cel != null)
            {
                celular.Remove(cel);
                Console.WriteLine("Celular eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("Celular no encontrado.");
            }
        }

        public void ActualizarCelular(string modelo)
        {
            var cel = celular.FirstOrDefault(x => x.Modelo == modelo);
            if (cel != null)
                {
                Console.WriteLine("Ingrese la nueva marca:");
                cel.Marca = Console.ReadLine();
                Console.WriteLine("Ingrese el nuevo año:");
                cel.Anio = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el nuevo precio:");
                cel.Precio = double.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el nuevo sistema operativo:");
                cel.SistemaOperativo = Console.ReadLine();
                Console.WriteLine("Ingrese la nueva cantidad de cámaras:");
                cel.Camaras = int.Parse(Console.ReadLine());
                Console.WriteLine("Celular actualizado correctamente.");
            }
            else
            {
                Console.WriteLine("Celular no encontrado.");
            }
        }

        public void ExportarExel()
        {
            if (celular.Count == 0)
            {
                Console.WriteLine("No hay celulares para exportar.");
                return;
            }

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Celulares");

            // Encabezados
            worksheet.Cell(1, 1).Value = "Marca";
            worksheet.Cell(1, 2).Value = "Modelo";
            worksheet.Cell(1, 3).Value = "Año";
            worksheet.Cell(1, 4).Value = "Precio";
            worksheet.Cell(1, 5).Value = "Sistema Operativo";
            worksheet.Cell(1, 6).Value = "Cámaras";

            // Datos
            for (int i = 0; i < celular.Count; i++)
            {
                var c = celular[i];
                worksheet.Cell(i + 2, 1).Value = c.Marca;
                worksheet.Cell(i + 2, 2).Value = c.Modelo;
                worksheet.Cell(i + 2, 3).Value = c.Anio;
                worksheet.Cell(i + 2, 4).Value = c.Precio;
                worksheet.Cell(i + 2, 5).Value = c.SistemaOperativo;
                worksheet.Cell(i + 2, 5).Value = c.Camaras;
            }

            worksheet.Columns().AdjustToContents();

            // Obtener ruta del escritorio
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string nombreArchivo = Path.Combine(desktopPath, "Celulares_exportadas.xlsx");

            workbook.SaveAs(nombreArchivo);

            Console.WriteLine($"✅ Archivo Excel exportado correctamente en el escritorio: {nombreArchivo}");

            // Abrir el archivo automáticamente (opcional)
            System.Diagnostics.Process.Start("explorer.exe", nombreArchivo);
        }
        public int ContarCelulares()
        {
            return celular.Count;
        }

        public void Salir()
        {
            Console.WriteLine("Saliendo del menú....");
        }
    }
}
