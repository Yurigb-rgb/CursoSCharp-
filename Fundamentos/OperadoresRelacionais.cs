using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos;
internal class OperadoresRelacionais
    {
        public static void Executar()
        {
            //double nota = 6.0;
            Console.Write("Digite a nota: ");
            double.TryParse(Console.ReadLine(), out double nota);
            double notaDeCorte = 7.0;

            Console.WriteLine("Nota inválida? {0}", nota > 10.0);
            Console.WriteLine("Nota inválida? {0}", nota < 0.0);
            Console.WriteLine("Perfeita? {0}", nota ==10.0); // DOIS == SIGNIFICA IGUAL
            Console.WriteLine("Tem como melhorar? {0}", nota != 10.0);//EXCLAMAÇÃO COM = SIGNIFICA DIFERENTE
            Console.WriteLine("Passou por média? {0}", nota >= notaDeCorte); // MAIOR IGUAL
            Console.WriteLine("Recuperação? {0}", nota < notaDeCorte);
            Console.WriteLine("Reprovado? {0}", nota <= 3.0); //MENOR IGUAL


        }
    }

