using System;
using System.Security.Cryptography.X509Certificates;

namespace Adivinar_numero_mejorado
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero = NumeroAleatorio();
            int intentos = 10, numeroIngresado = 0;
            string opcion = "";
            while (opcion != "no")
            {
                if (intentos > 0)
                {
                    Console.WriteLine("Adivina el numero, tienes " + intentos + " intentos" + numero);
                    numeroIngresado = int.Parse(Console.ReadLine());
                    if (numeroIngresado == numero)
                    {
                        Console.WriteLine("Felicidades adivinate, el numero era: " + numero);
                        intentos = 0;
                    }
                    else if (numeroIngresado > numero)
                    {
                        Console.WriteLine("El numero que ingresaste es mayor al numero Correcto");
                        intentos--;
                    }
                    else if (numeroIngresado < numero)
                    {
                        Console.WriteLine("El numero que ingresaste es menor al numero Correcto");
                        intentos--;
                    }
                }
                
                else if (intentos == 0)
                {
                    Console.WriteLine("Quieres seguir jugando? (si o no)");
                    opcion = Console.ReadLine();
                    if (opcion == "si")
                    {
                        intentos = 7;
                        numero = NumeroAleatorio();
                    }
                    else
                    {
                        opcion = "no";
                    }

                }
            }
            
        }
        public static int NumeroAleatorio() 
        {
            Random numeroAleatorio = new Random();
            int numero;
            numero = numeroAleatorio.Next(1, 101);
            return numero;
        }
    }
}
