using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Práctica_3;

namespace Práctica3
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado>();
            Console.WriteLine("-Registro de empleados-\n");

            while (true)
            {
                Console.WriteLine("Elige el tipo de empleado para registrar:");
                Console.WriteLine("1 - Empleado administrativo");
                Console.WriteLine("2 - Empleado por comisión");
                Console.WriteLine("0 - Terminar y mostrar resultados");
                Console.Write("Opción: ");
                string? opcion = Console.ReadLine()?.Trim();

                if (opcion == "0") break;

                if (opcion == "1")
                {
                    var admin = new Empleado_Administrativo();
                    admin.Nombre = LeerTexto("Nombre: ");
                    admin.Edad = LeerEntero("Edad: ");
                    admin.Puesto = LeerTexto("Puesto: ");
                    admin.SalarioMensual = LeerDecimal("Salario mensual: ");
                    empleados.Add(admin);
                    Console.WriteLine("Empleado administrativo agregado.\n");
                }
                else if (opcion == "2")
                {
                    var com = new Empleado_Comision();
                    com.Nombre = LeerTexto("Nombre: ");
                    com.Edad = LeerEntero("Edad: ");
                    com.Puesto = LeerTexto("Puesto: ");
                    com.SalarioBase = LeerDecimal("Salario base: ");
                    com.Ventas = LeerDecimal("Ventas totales del periodo: ");
                    com.PorcentajeComision = LeerDecimal("Porcentaje de comisión: ");
                    empleados.Add(com);
                    Console.WriteLine("Empleado por comisión agregado.\n");
                }
                else
                {
                    Console.WriteLine("Opción no válida — intenta 0, 1 o 2.\n");
                }
            }

            Console.WriteLine("\n--- Resultados de empleados y salarios ---\n");
            foreach (var e in empleados)
            {
                Console.WriteLine(e.ToString());
                decimal salario = e.CalcularSalario();
                Console.WriteLine($"Salario calculado: {salario.ToString("C")}\n");
            }

        }

        static string LeerTexto(string prompt)
        {
            string? input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(input));
            return input!.Trim();
        }

        static int LeerEntero(string prompt)
        {
            int value;
            string? input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine();
            } while (!int.TryParse(input, out value) || value < 0);
            return value;
        }

        static decimal LeerDecimal(string prompt)
        {
            decimal value;
            string? input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine()?.Trim();
                if (input == null) continue;
                input = input.Replace(',', '.');
            } while (!decimal.TryParse(input, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out value) || value < 0);
            return value;
        }
    }
}
