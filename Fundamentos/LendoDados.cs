using System;
using System.Globalization;

namespace CursoCSharp.Fundamentos;
internal class LendoDados
 {  

        public static void Executar()
        {
            Console.Write("Qual é o seu nome?");
            string nome = Console.ReadLine(); //Console.ReadLine(); ele faz a leitura e o resultado da chamada vai ser armazenado uma variavel apriora uma string ou seja você poderá digitar o valor ou frase que quiser ele identificará

            Console.Write("Qual é a sua idade? ");
            int idade = int.Parse(Console.ReadLine()); // Parse é usado para converter uma string para um int 

            Console.Write("Qual é o seu salario? ");
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine($"{nome} {idade} R${salario}");
           

       }
    
}
