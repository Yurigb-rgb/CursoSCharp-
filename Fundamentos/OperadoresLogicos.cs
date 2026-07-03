using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos;

    internal class OperadoresLogicos
    {
        public static void Executar()
        { //Operadores binarios são aqueles que operam em cima de 2 operando ex: executouTrabalho1 && executouTrabalho2;
            var executouTrabalho1 = true;
            var executouTrabalho2 = false;

            bool comprouTv50 = executouTrabalho1 && executouTrabalho2; //Operardor Binario
            Console.WriteLine("Comprou a Tv de 50? {0}");

            var comprouSorvete = executouTrabalho1 || executouTrabalho2; //Operador Binario
            Console.WriteLine("Comprou o sorvete? {0}", comprouSorvete);

            var comprouTv32 = executouTrabalho1 ^ executouTrabalho2; //Operador binario
            Console.WriteLine("Comprou a Tv 32? {0}", comprouTv32);

            Console.WriteLine("Mais saudável? {0}", !comprouSorvete); //Operador unario


        }
   }

