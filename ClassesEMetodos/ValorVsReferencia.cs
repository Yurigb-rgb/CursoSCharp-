using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CursoCSharp.ClassesEMetodos
{
    public class Dependente
    {
        public string Nome;
        public int Idade;
    }
        
    internal class ValorVsReferencia
    {
        public static void Executar()
        {
            int numero = 3;
            int copiadoNumero = numero;
            Console.WriteLine($"{numero} {copiadoNumero}");

            numero++;
            Console.WriteLine($"{numero} {copiadoNumero}");

            Dependente dep = new Dependente { Nome = "Beto",
                Idade = 20};
            Dependente copiadep = dep;
            Console.WriteLine($"{dep.Nome} {copiadep.Nome}");
            Console.WriteLine($"{dep.Idade} {copiadep.Idade}");

            copiadep.Nome = "Renato";
            dep.Idade = 22;

            Console.WriteLine($"{dep.Nome} {copiadep.Nome}");
            Console.WriteLine($"{dep.Idade} {copiadep.Idade}");

        }
    }
}
