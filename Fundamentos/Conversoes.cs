using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos
{
    internal class Conversoes
    {
        public static void Executar() 
        {
            int inteiro = 10; //Aqui você está convertento uma variavel com armazenamento menor (int) para uma maior (double) então não haverá risco pois consiguirá suprir o valor 
            double quebrado = inteiro;
            Console.WriteLine(quebrado);

            double nota = 9.7;
            int notaTruncada = (int)nota; // Colocando o int entre parenteses você automaticamente está avisando para o sistema que se responsabiliza por perder alguns dado devido a troca de variante de int (armazenamento menor) para double (armazenamento maior
            Console.WriteLine("Nota truncada: {0}", notaTruncada);

            Console.WriteLine("Digite sua idade:");//Aqui fizemos uma conversão entre uma string e um inteiro usando INT.PARSE  
            string idadeString = Console.ReadLine();
            int idadeInteiro = int.Parse(idadeString);
            Console.WriteLine("Idade inserida: {0} ", idadeInteiro);

            idadeInteiro = Convert.ToInt32(idadeString);
            Console.WriteLine("Resultado: {0}",idadeInteiro);

            Console.Write("Digite o primeiro numero: ");
            string palavra = Console.ReadLine();
            int numero1;
            int.TryParse(palavra, out numero1);
            Console.WriteLine("Resultado 1: {0}", numero1); //O tryparse ele é o utilizado para tentar fazer as conversoes caso ele não retorno ele enviará o numero padrão 0

            Console.Write("Digite o segundo numero: ");
            int.TryParse(Console.ReadLine(), out int numero2);
            Console.WriteLine("Resultado 2: {0}", numero2);

            var cpf = 11287750931;

        }

    }
}
