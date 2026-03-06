using System;

namespace Parcial1Programacion1G2
{
    public class Moto : Vehiculo
    {
        // Atributo adicional
        public int Cilindraje { get; set; }

        // Constructor
        public Moto(string marca, string modelo, int anio, int cilindraje) : base(marca, modelo, anio)
        {
            Cilindraje = cilindraje;
        }

        // Sobrescribir MostrarInformacion()
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Cilindraje: " + Cilindraje + " cc");
        }

        // Sobrescribir Encender()
        public override void Encender()
        {
            Console.WriteLine("La moto está encendida y acelerando.");
        }
    }
}