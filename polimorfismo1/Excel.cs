using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polimorfismo1
{
    internal class Excel : Exportar
    {
       public Excel(string nombre, string contenido) : base(nombre, contenido)
        {

        }
        public override void ExportarDatos()
        {
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),$"{Nombre}.xlsx");

            File.WriteAllText(ruta, Contenido);

            Console.WriteLine($"Archivo Excel Creado:{ruta }");
        }

    }
}
