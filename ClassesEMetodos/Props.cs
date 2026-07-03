using CursoCSharp.ClassesEMetodos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CursoCSharp.ClassesEMetodos
{
    public class CarroOpcional
    {
        double desconto = 0.1;

        string nome;
        public string Nome
        {

            get
            {
                return "opcional " + nome;
            }
            set
            {
                nome = value;
            }

        }
    // PROPRIEDADE AUTOIMPLEMENTADA. 
        public double Preco { get; set; }


        public double PrecoComDesconto
        {
            get => Preco - (desconto * Preco);

        }
        public CarroOpcional() {
        }

        public CarroOpcional(string nome, double preco, int v)
        {
            Nome = nome;
            Preco = preco;
        
        }
        
     }
}

    internal class Props
    {      
       public static void Executar()
        {
        var op1 = new CarroOpcional ("Ar-Condicionado", 3499,99);

        Console.WriteLine(op1.PrecoComDesconto);
        Console.WriteLine(op1.Preco);

        var op2 = new CarroOpcional();
        op2.Nome = "Direção eletrica";
        op2.Preco = 2349.9;

        Console.WriteLine(op1.Nome);
        Console.WriteLine(op1.Preco);

        Console.WriteLine(op2.Nome);
        Console.WriteLine(op2.Preco);
        Console.WriteLine(op2.PrecoComDesconto);


        }

    }

