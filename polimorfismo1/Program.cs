using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Selecciona una opción:");
            Console.WriteLine("1) Exportar a Excel (.xlsx)");
            Console.WriteLine("2) Exportar a Texto (.txt)");
            Console.WriteLine("0) Salir");
            Console.Write("Opción: ");
            string opcion = Console.ReadLine()?.Trim();

            if (opcion == "0" || string.IsNullOrEmpty(opcion))
                return;

            Console.Write("Nombre del archivo (sin extensión): ");
            string nombre = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("Nombre no válido. Saliendo.");
                return;
            }

            Console.WriteLine("Introduce el contenido (pulsa ENTER para terminar):");
            string contenido = Console.ReadLine() ?? string.Empty;

            Exportar exportar = null;

            switch (opcion)
            {
                case "1":
                    exportar = new Excel(nombre, contenido);
                    break;
                case "2":
                    // Pasamos el nombre con extensión .txt al constructor base
                    exportar = new Exportar(nombre + ".txt", contenido);
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    return;
            }

            try
            {
                exportar.ExportarDatos();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al exportar: {ex.Message}");
            }

            Console.WriteLine("Proceso finalizado. Pulsa una tecla para salir...");
            Console.ReadKey();
        }
    }
}
