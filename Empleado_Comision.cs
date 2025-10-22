using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Práctica_3
{
    internal class Empleado_Comision : Empleado
    {
        public decimal SalarioBase { get; set; }
        public decimal Ventas { get; set; }
        public decimal PorcentajeComision { get; set; }

        public override decimal CalcularSalario()
        {
            return SalarioBase + (Ventas * PorcentajeComision / 100m);
        }

        public override string ToString()
        {
            return base.ToString()
                + $", Tipo: Por Comisión, Salario base: {SalarioBase.ToString("C")}, " +
                  $"Ventas: {Ventas.ToString("C")}, Comisión: {PorcentajeComision}%";
        }
    }
}
