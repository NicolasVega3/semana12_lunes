using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana12_ejem_02
{
    internal class ClaseMetodos
    {
        public static void ReemplazarValor(int post, int ele) 
        {
            Program.valorNumero[post-1]=ele;
        }
    }
}
