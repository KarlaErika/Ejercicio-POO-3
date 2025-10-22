using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Práctica_3
{
    internal class Empleado
    {
        //Propiedades comunes
        public string Nombre { get; set; } = "";
        public int Edad { get; set; }
        public string Puesto { get; set; } = "";

        // Método virtual
        public virtual decimal CalcularSalario()
        {
            return 0m;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre}, Edad: {Edad}, Puesto: {Puesto}";
        }
    }
}
    