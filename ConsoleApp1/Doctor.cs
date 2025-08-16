using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Doctor : MostrarDatos
    {
        //número de legajo(int)
        //años de experiencia(short), apellido, nombre, especialidad(string)

        private int nroLegajo;
        private short experiencia;
        private string especialidad;
        private string apellido;
        private string nombre;

        public int NroLegajo
        {
            get { return nroLegajo; }
            set { nroLegajo = value;}
        }

        public short Experiencia
        {
            set { experiencia = value; }
            get { return experiencia; }
        }

        public string Especialidad
        {
            set { especialidad = value; }
            get { return especialidad; }
        }

        public string Apellido
        {
            set { apellido = value; }
            get { return apellido; }
        }

        public string Nombre
        {
            set { nombre = value; }
            get { return nombre; }
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"NRO LEGAJO {this.NroLegajo} - NOMBRE {this.Nombre} - APELLIDO : {this.Apellido} - ESPECIALIDAD : {this.especialidad} - EXPERIENCIA : {this.Experiencia}");
        }


    }
}
