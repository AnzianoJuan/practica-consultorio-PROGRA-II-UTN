using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Paciente : MostrarDatos
    {
        //        Los datos de los
        //pacientes son: DNI(long), apellido, nombre(string), fecha de nacimiento(DateTime),
        //edad, obra social(string).

        private long dni;
        private string nombre;
        private string apellido;
        private DateTime fecNac;
        private string obraSocial;

        public long Dni
        {
            set { dni = value; }
            get { return dni; }
        }

        public string Nombre
        {
            set { nombre = value; }
            get { return nombre; } 
        }

        public string Apellido
        {
            set { apellido = value; }
            get { return apellido; }
        } 

        public DateTime FecNac
        {
            set { fecNac = value; }
            get { return fecNac; }
        }

        public int Edad
        {
            get 
            { 
                if(FecNac.Month < DateTime.Now.Month || FecNac.Month == DateTime.Now.Month && FecNac.Day <= DateTime.Now.Day)
                {
                    return DateTime.Now.Year - FecNac.Year;
                }
                else
                {
                    return DateTime.Now.Year - FecNac.Year - 1;
                }
            }
            
        }

        public string ObraSocial
        {
            set { obraSocial = value; }
            get { return obraSocial; }
        
        }


        public void MostrarDatos()
        {
            Console.WriteLine($"DNI : {this.dni} - NOMBRE : {this.nombre} - APELLIDO : {this.apellido} - EDAD {this.Edad} - OBRA SOCIAL : {this.ObraSocial}");
        }


    }
}
