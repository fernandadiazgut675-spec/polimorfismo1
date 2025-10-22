using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo1
{
    internal class Exportar
    {
        public Exportar(string nombre,string contenido)
        {
            Nombre = nombre;
            Contenido = contenido;
        }

        public string Nombre { get; set; }
        public string Contenido { get; set; }
        public virtual void ExportarDatos()
        {
            string ruta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop), $"{Nombre}");

            File.WriteAllText( ruta, Contenido );
            Console.WriteLine($"Archivo exportado como TXT en {ruta}");
            
        }
    }
}
