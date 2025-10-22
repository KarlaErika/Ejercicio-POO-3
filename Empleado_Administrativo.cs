using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Práctica_3
{
    internal class Empleado_Administrativo : Empleado
    {
        public decimal SalarioMensual { get; set; }

        public override decimal CalcularSalario()
        {
            return SalarioMensual;
        }

        public override string ToString()
        {
            return base.ToString()
                + $", Tipo: Administrativo, Salario mensual: {SalarioMensual.ToString("C")}";
        }
    }
}
