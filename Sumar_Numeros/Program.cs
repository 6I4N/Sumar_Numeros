// Pide un número N y muestra la suma total.

namespace Sumar_Numeros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un número:");
            int N = int.Parse(Console.ReadLine());

            int suma = 0;

            for (int i = 1; i <= N; i++)
            {
                suma += i;
            }

            Console.WriteLine("La suma total es: " + suma);
        }
    }
}