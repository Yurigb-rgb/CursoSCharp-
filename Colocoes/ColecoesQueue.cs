using CursoCSharp.ClassesEMetodos;
using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colocoes
{
    internal class ColecoesQueue
    {
        public static void Executar()
        {
            var fila = new Queue<string>();
            {
                fila.Enqueue("Fulano"); //ENQUEUE infilera ou "adiciona"
                fila.Enqueue("Sicrano");
                fila.Enqueue("Beltrano");
                fila.Enqueue("Beltrano");
               

                Console.WriteLine(fila.Peek()); //Peek pega o primeiro da lista mas não apaga os outros
                Console.WriteLine(fila.Count);// Conta quantos elementos tem na fila

                Console.WriteLine(fila.Dequeue()); //DEQUEUE desenfilera ou "tira"
                Console.WriteLine(fila.Count);

                foreach(var pessoa in fila) //cada pessoa que existe dentro da fila, execute o código abaixo
                {
                    Console.WriteLine(pessoa);
                }
                var salada = new Queue();
                salada.Enqueue(3);
                salada.Enqueue("Item");
                salada.Enqueue(true);
                salada.Enqueue(3.14);

                Console.WriteLine(salada.Contains ("item"));
                Console.WriteLine(salada.Contains ("Item"));

              
            } 
        }
    }
}
