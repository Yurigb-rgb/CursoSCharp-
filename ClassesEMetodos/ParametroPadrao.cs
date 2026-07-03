using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    internal class ParametroPadrao
    {
        public static int Somar(int a = 2, int b  = 3)
        {
            return a + b;
        }
        public static void Executar()
        {
            Console.WriteLine(Somar(10, 20));
            Console.WriteLine(Somar(20));
            Console.WriteLine(Somar(2, 20));


        }
    }
}
