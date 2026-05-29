using SimuladorAutomovi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SimuladorAutomovil
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese marca: ");
            string marca = Console.ReadLine();

            Console.Write("¿Caja automática? (s, n): ");
            string respuestaUsuario = Console.ReadLine();

            bool cajaAutomatica = respuestaUsuario.ToLower() == "s";


            Automovil automovil = new Automovil(marca, cajaAutomatica );


            int op = 0;
            string aviso = "";

            while (op != 7)
            {
                Console.Clear();

                Console.WriteLine(" TABLERO IDENTIFICADOR " + automovil.Identificador);

                Console.WriteLine(
                    $"Motor: {(automovil.MotorEncendido ? "ON" : "OFF")}"
                );

                Console.WriteLine(
                    $"Velocidad: {automovil.VelocidadActual} km/h"
                );

                Console.WriteLine(
                    $"Modo crucero: {(automovil.ModoCrucero ? "ACTIVO" : "INACTIVO")}"
                );

                if (!string.IsNullOrEmpty(aviso))
                {
                    Console.WriteLine($"AVISO: {aviso}");
                }

                Console.WriteLine();

                Console.WriteLine("1- Encender/Apagar");
                Console.WriteLine("2- Acelerar");
                Console.WriteLine("3- Acelerar con parametro");
                Console.WriteLine("4- Frenar");
                Console.WriteLine("5- Frenar con parametro");
                Console.WriteLine("6- Activar crucero");
                Console.WriteLine("7- Salir");

                op = Convert.ToInt32(Console.ReadLine());


                switch (op)
                {
                    case 1:

                        aviso = automovil.EncenderApagar();

                        break;


                    case 2:

                        aviso = automovil.Acelerar();

                        break;


                    case 3:

                        Console.Write("Ingrese km/h: ");

                        int kilometrosAcelerar =
                            Convert.ToInt32(
                            Console.ReadLine());

                        aviso = automovil.Acelerar(
                            kilometrosAcelerar);

                        break;


                    case 4:

                        aviso = automovil.Frenar();

                        break;


                    case 5:

                        Console.Write("Ingrese km/h: ");

                        int kilometrosFrenar =
                            Convert.ToInt32(
                            Console.ReadLine());

                        aviso = automovil.Frenar(
                            kilometrosFrenar
                        );

                        break;


                    case 6:

                        aviso = automovil.ActivarCrucero();

                        break;
                }
            }
        }
    }
}