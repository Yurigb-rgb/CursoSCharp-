using System;
using System.Globalization;

namespace CursoCSharp.Fundamentos
{
    internal class FormatandoNumero
    {
        public static void Executar() //To.String SERVE PARA TRANSFORMAR O VALOR NUMERICO EM UMA STRING
        {
            double valor = 15.175;
            Console.WriteLine(valor.ToString("f1"));//Você utilizando ele,você terá uma unica casa decimal e ele arredondará o valor ou seja 15,2
            Console.WriteLine(valor.ToString("C")); // Você utilizando o "C" significa currency ou seja uma moeda ele transforma numeros normais e valores monetarios ex? R$ 15,18
            Console.WriteLine(valor.ToString("P")); // O P significa porcetual ou seja o valor 15.175 ele multiplicou por 100 dando o valor de 1.517,50%
            Console.WriteLine(valor.ToString("#.##"));// As serquilhas significa que você quer um numero com 2 casas decimais também pode ser utilizado o f2 15,18 

            CultureInfo cultura = new CultureInfo("pt-BR");
            Console.WriteLine(valor.ToString("C0", cultura));//Currenci c0 significa que ele não terá nenhuma casa decimal

            int inteiro = 256;
            Console.WriteLine(inteiro.ToString("D10"));//Serve pra que quando você queira transformar o numero pra texto e queira que o zero apareça você usa o simbolo (D10) EX;0000000256

        }
    }
}
 