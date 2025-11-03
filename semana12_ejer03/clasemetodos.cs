using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana12_ejer03
{
    internal class clasemetodos
    {
        public static void InsertaValores(int pos, int ele) 
        {
            int valorPosicion;

            Array.Resize(ref Program.valorNumerico, (Program.valorNumerico.Length+1));

            for (int i = (Program.valorNumerico.Length-1); i >= 0; i--)
            {
                if (i == (pos - 1))
                {
                    Program.valorNumerico[i] = ele;
                    break;
                }
                else 
                {
                    valorPosicion=Program.valorNumerico[i-1];
                    Program.valorNumerico[i] = valorPosicion;
                }
            }
        }
    }
}
