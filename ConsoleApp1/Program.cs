using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {

        static string cadena;
        const int MAX = 4;
        static Paciente[] pacientes = new Paciente[MAX];
        static int contadorPacientes = 0;

        static void Main(string[] args)
        {
            int nLegajo;
            short Exp;
            long dni;
            string cont = "S";
            Doctor doctor = new Doctor();
            DateTime fecNac;
            Console.WriteLine("--- DATOS DEL DOCTOR ---");

            SaltoDeLinea();

            Console.Write("INGRESA NOMBRE : ");
            cadena = Console.ReadLine();

            doctor.Nombre = cadena;

            Console.Write("INGRESA APELLIDO : ");
            cadena = Console.ReadLine();
            doctor.Apellido = cadena;

            Console.Write("LEGAJO : ");
            cadena = Console.ReadLine();

            tryParses(cadena, out nLegajo);
            doctor.NroLegajo = nLegajo;


            Console.Write("AÑOS DE EXPERIENCIA : ");
            cadena = Console.ReadLine();

            tryParses(cadena, out Exp);
            doctor.Experiencia = Exp;

            Console.Write("ESPECIALIDAD : ");
            cadena = Console.ReadLine();



            Console.WriteLine("--- DATOS DEL PACIENTE ---");

            for(int i = 0; i < MAX; i++)
            {
                SaltoDeLinea();
                Console.WriteLine($" - PACIENTE {i + 1}");

                pacientes[i] = new Paciente();

                Console.Write($"INGRESA DNI : ");
                cadena = Console.ReadLine();

                tryParses(cadena, out dni);
                pacientes[i].Dni = dni;

                Console.Write("INGRESA NOMBRE : ");
                cadena = Console.ReadLine();

                pacientes[i].Nombre = cadena;

                Console.Write("INGRESA APELLIDO : ");
                cadena = Console.ReadLine();

                pacientes[i].Apellido = cadena;

                Console.Write("INGRESA FECHA DE NACIMIENTO : ");
                cadena = Console.ReadLine();

                tryParses(cadena, out fecNac);
                pacientes[i].FecNac = fecNac;

                Console.Write("INGRESA OBRA SOCIAL : ");
                cadena = Console.ReadLine();
                pacientes[i].ObraSocial = cadena;

            }

            Console.Clear();

            Console.WriteLine("DATOS DEL DOCTOR : ");

            doctor.MostrarDatos();

            SaltoDeLinea();

            Console.WriteLine("DATOS DEL CLIENTE : ");
            foreach(Paciente p in pacientes)
            {
                p.MostrarDatos();
            }


        }

        static void tryParses(string cadena, out int nLegajo)
        {
            while (!int.TryParse(cadena, out nLegajo))
            {
                Console.Write("INGRESA EL NUMERO DE LEGAJO CORRECTMENTE : ");
                cadena = Console.ReadLine();
            }
        }

        static void tryParses(string cadena, out short exp)
        {
            while (!short.TryParse(cadena, out exp))
            {
                Console.Write("INGRESE CORRECTAMENTE LA EXPERIENCIA : ");
                cadena = Console.ReadLine();
            }
        }

        static void tryParses(string cadena, out long dni)
        {
            while (!long.TryParse(cadena, out dni))
            {
                Console.Write("INGRESA DE FORMA CORRECTA : ");
                cadena = Console.ReadLine();
            }
        }

        static void tryParses(string cadena , out DateTime fecNac)
        {
            while(!DateTime.TryParse(cadena , out fecNac))
            {
                Console.Write("INGRESA NUEVAMENTE : ");
                cadena = Console.ReadLine();
            }
        }

    

        static void SaltoDeLinea()
        {
            Console.WriteLine();
        }

    }
}
