using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.EstruturaDeControle
{
    internal class EstruturaFor
    {
        public static void Executar()
        {
            for(int i = 0;  i <= 10; i++)
             {
                Console.WriteLine($"O valor de i é {i}.");
                i++;
            }

            double somatorio = 0;
            string entrada;

            Console.Write("Informe o tamanho da turma: ");
            entrada = Console.ReadLine();
            int.TryParse(entrada, out int tamanhodaTurma);

            for (int i = 1; i < tamanhodaTurma; i++)
            {
                Console.Write("Informe a nota do aluno {0}: ", i);
                entrada = Console.ReadLine();
                double.TryParse(entrada, out double notaAtual);

                somatorio += notaAtual;

            }

            double media = tamanhodaTurma > 0 ? somatorio / tamanhodaTurma : 0;
            Console.WriteLine("Media da turma: {0}", media);
        }
    }
}
