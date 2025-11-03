using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana12_ejer03
{
    internal class Program
    {
        public static int[] valorNumerico = { 1, 2, 3, 4, 5 };
        static void Main(string[] args)
        {
            int pos = 3, ele = 10;

            clasemetodos.InsertaValores(pos, ele);

            for (int i = 0; i < valorNumerico.Length; i++) 
            {
                Console.WriteLine(valorNumerico[i]);
            }
        }
    }
}
