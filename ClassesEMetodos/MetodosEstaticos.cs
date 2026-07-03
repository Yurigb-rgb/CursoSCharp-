
using CursoCSharp.ClassesEMetodos;
using System.Data;

namespace CursoCSharp 
{
    public class CalculadoraEstatica
    {
        public static int Somar(int a, int b)
        {
            return a + b;
        }

        internal static void Executar()
        {
            throw new NotImplementedException();
        }

        public int Multiplicar(int a, int b)
        {
          return a * b;
        }
        class MetodosEstatico
        {
            public static void Executar()
            {
                var Resultado = CalculadoraEstatica.Somar(50, 60);
                Console.WriteLine("Resultado " + Resultado);

                CalculadoraEstatica calc = new CalculadoraEstatica();
                Console.WriteLine(calc.Multiplicar(80, 89));

            }
        }
    }
} 
