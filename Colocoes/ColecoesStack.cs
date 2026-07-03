using System;
using System.Collections;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colocoes
{
    internal class ColecoesStack
    {
        public static void Executar()
        {
            var pilha = new Stack();

            pilha.Push(3);
            pilha.Push('a');
            pilha.Push(true);
            pilha.Push(3.45f);

            foreach (var item in pilha)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine($"\nPop: {pilha.Pop()}");
            foreach (var item in pilha)
            {
                Console.Write($"\npeek: {pilha.Peek()}");
                Console.WriteLine(pilha.Count);
                
            }

    }
}
}


