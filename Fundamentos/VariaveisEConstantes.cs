using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos;

internal class VariaveisEConstantes
    {
        public static void Executar()
        {
            //area da circunferencia
            //Variavel tipo double é o valor real que aceita casas decimais 4.0, 4.5 etc
            double raio = 4.5;
            const double PI = 3.14;
            // Uma constante não poderá ser mudada durante todo o algoritmo ex: const double PI = 3.14; permanecerá até o final do algoritmo

            raio = 5.5;
            //PI = 3.1415; NÃO PODE MUDAR

            double area = PI * raio * raio;
            Console.WriteLine(area);
            Console.WriteLine("Area é " + area);
            // Na linha 24 ocorreu o seguinte  uma concatenação ou seja entre os parentesês Console.WriteLine("Area é " +  area); chamei uma stringe junto com o double com o seguinte resultado: a Area é 94,985

            //tipos internos
            // Variavel bool chamado pra verdadeiro ou falso (true or false)
            bool estaChovendo = true;
            Console.WriteLine("Está chovendo " + estaChovendo);

            byte Idade = 45;
            Console.WriteLine("Idade " + Idade);

            sbyte saldoDeGols = sbyte.MinValue;
            Console.WriteLine("Saldo de Gols " + saldoDeGols);

            short salario = short.MaxValue;
            Console.WriteLine("Salario " + salario);

            int menorValorInt = int.MinValue; // mais usado dos inteiros!
            Console.WriteLine("manor int " + menorValorInt);

            uint populacaoBrasileira = 207_600_000;
            Console.WriteLine("Populção Brasileira " + populacaoBrasileira);

            long menorValorLong = long.MinValue;
            Console.WriteLine("Menor valor " + menorValorInt);

            ulong populacaoMundial = 7_600_000_000;
            Console.WriteLine("População Mundial " + populacaoMundial);

            float precoComputador = 1299.99F;
            Console.WriteLine("Preço do computador " + precoComputador);

            double valorDeMercadoDaAple = 100_000_000_000.00; // Mais usado
            Console.WriteLine("Valor apple " + valorDeMercadoDaAple);

            decimal distanciaEntreEstrelas = decimal.MaxValue;
            Console.WriteLine("Distância entre Estrelas " + distanciaEntreEstrelas);

            Char letra = 'b'; // na variavel char você usa ASPAS SIMPLES ('')
            Console.WriteLine("Letra " + letra);

            string texto = "Seja bem vindo ao curso de C#";
            Console.WriteLine(texto);

        }
    }
