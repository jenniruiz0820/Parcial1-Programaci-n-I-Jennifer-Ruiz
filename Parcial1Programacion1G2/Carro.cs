using System;

namespace Parcial1Programacion1G2
{
    public class Carro : Vehiculo
    {
        // Atributo adicional
        public int NumeroPuertas { get; set; }

        // Constructor que llama a la base (Vehiculo) e incluye el año
        public Carro(string marca, string modelo, int anio, int numeroPuertas) : base(marca, modelo, anio)
        {
            NumeroPuertas = numeroPuertas;
        }

        // Sobrescribir MostrarInformacion()
        public override void MostrarInformacion()
        {
            base.MostrarInformacion(); // Llama a la info de la clase padre
            Console.WriteLine("Número de puertas: " + NumeroPuertas);
        }

        // Sobrescribir Encender()
        public override void Encender()
        {
            Console.WriteLine("El carro se ha encendido. Listo para el viaje.");
        }
    }
}