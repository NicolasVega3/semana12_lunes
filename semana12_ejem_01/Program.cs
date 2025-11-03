using System;

namespace semana12_ejem_01
{
    internal class Program
    {
        //si declaramos un arreglo aqui se pone como un arreglo global
        //con el public recien se hace publico para metodos y clases
        public static int[] valorNumero = new int[0]; 

        static void Main(string[] arg)
        {
            // dentro de un metodo el arreglo se pondria como metodo local
            int numero;
            char seguir;

            do
            {
                Console.Write("Ingrese un número: ");
                numero = Convert.ToInt32(Console.ReadLine());


                Arreglos.InsertarValor(numero);

                ListaArreglo();

                //consultar si deseamos seguir ingresando numeros
                Console.Write("\nDesea seguir [S/N]: ");
                seguir = Convert.ToChar(Console.ReadLine().ToUpper());

            } while (seguir == 'S');

        }
        static void ListaArreglo()
        {
            for (int i = 0; i < valorNumero.Length; i++)
            {
                Console.Write(" | " + valorNumero[i]);
            }
        }
    }
}
