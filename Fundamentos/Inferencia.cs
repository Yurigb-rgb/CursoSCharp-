using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Fundamentos;
internal class Inferência
{
    
    
        public static void Executar()
    {
        var nome = "Leonardo"; //Inferencia identifica automaticamente a variavel ou seja  var nome = "Leonardo" nessa situação por conta das aspas duplas ela identificou que seria uma string
                               //var nome = "Yuri";
                               //var idade = 25;
                               // var ativo = true;

        Console.WriteLine(nome);
        //nome = 123; voce não consegue trocar o tipo int em string

        //int idade; na inferencia você não pode declarar o valor desejavel em outra linha, é necessario inicializar a variavel no momento da declaração  declaração 
        var idade = 32;
        Console.WriteLine(idade);

        int a;  //Declaração de uma variavel, se caso utilizar VAR Não pode usar sem o iniciador ex: var a = 3
        a = 3;
        int b = 2; //declaração de uma variavel com a inicialização (=2;) 

        Console.WriteLine(a + b);
        

    }
}

