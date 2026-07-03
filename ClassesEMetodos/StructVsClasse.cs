using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CursoCSharp.ClassesEMetodos
{
    public struct Sponto
    {
        public int X;
        public int Y;
    }
    public class Cponto
    {
        public int X;
        public int Y;
    }

    internal class StructVsClasse
    {
        public static void Executar()
        {
            Sponto ponto1 = new Sponto { X = 1, Y = 3};
            Sponto copiaponto1 = ponto1;
            ponto1.X = 3;

            Console.WriteLine("Ponto 1 X:{0}", ponto1.X);
            Console.WriteLine("Copia do Ponto 1 X:{0}",copiaponto1.X);

            Cponto ponto2 = new Cponto { X = 2, Y = 3 };
            Cponto copiaponto2 = ponto2;
            ponto2.X = 2;

            Console.WriteLine("Ponto 1 X:{0}", ponto2.X);
            Console.WriteLine("Ponto 1 X:{0}", copiaponto2.X);
        }
    }
}
