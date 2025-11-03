using System;

namespace semana12_ejem_02
{
    internal class Program
    {
        public static int[] valorNumero = { 1, 2, 3, 4, 5 };
        static void Main(string[] args)
        {
            int pos, nuevoValor;

            Console.Write("Ingrese el indice a modificar: ");
            pos =Convert.ToInt32(Console.ReadLine());

            Console.Write("Ingrese el nuevo valor: ");
            nuevoValor = Convert.ToInt32(Console.ReadLine());

            ClaseMetodos.ReemplazarValor(pos, nuevoValor);

            for (int i = 0; i < valorNumero.Length; i++) 
            {
                Console.WriteLine(valorNumero[i]);
            }
        }
    }
}
