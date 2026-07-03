using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturaDeControle
{
    internal class EstruturaIf
    {
        public static void Executar()
            //A estrutura de controle serve para selecionar um conjunto ou uma senteças de codigos para executado ou não 
        {
            //exemplos de if
            int idade = 18;

            if (idade >= 18)
            {
                Console.WriteLine("Você é maior de idade!");
            }

            //dentro dos pararentes a expressão sempre irá retornar verdadeiro ou falso
            bool bomComportamento = false;
            string entrada;

            Console.WriteLine("digite a nota do aluno: ");
            entrada = Console.ReadLine();
            double.TryParse(entrada, out double nota);

            Console.WriteLine("Possui bom comportamento (S/N): ");
            entrada = Console.ReadLine();

            //if (entrada == "S" || entrada == "s") ;
             //omComportamento |= true;

            //bomComportamento = entrada == "S" || entrada== "s";
            bomComportamento = entrada.ToLower() == "s";
            {
                Console.WriteLine("Quadro de honra!");
            }



        }
    }
}
