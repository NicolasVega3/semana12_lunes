using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana12_ejem_01
{
    public class Arreglos
    {
        //creamos un metodo para cambiar el tamaño del arreglo e ingresar un valor al arreglo en el ultimo indice
        public static void InsertarValor(int ele) 
        {
            //para cambiar el tamaño de un arreglo
            Array.Resize(ref Program.valorNumero,Program.valorNumero.Length+1);

            //asignamos el valor ingresado en el parametro a la ultima posicion del arreglo
            Program.valorNumero[Program.valorNumero.Length - 1] = ele;
        }
    }
}
