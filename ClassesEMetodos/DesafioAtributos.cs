using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CursoCSharp.ClassesEMetodos
{
    internal class DesafioAtributos
    {
       int a = 10;
       //static int a = 10;
        public static void Executar()
        {
            //static 
            //Console.WriteLine(a);

            //Instancia
            DesafioAtributos desafio = new DesafioAtributos(); 
            Console.WriteLine(desafio.a);
        
        }
    }
}
