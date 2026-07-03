using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public class Cliente
    {
        public string Nome;
        readonly DateTime Nascimento;

        public Cliente (string nome, DateTime nascimento)
        {
            Nome = nome;
            Nascimento = nascimento;

            Nascimento = new DateTime(2005, 04, 03);
        }
        public string GetDataDeNascimento ()
        {
            return string.Format("{0}/{1}/{2}", Nascimento.Day, Nascimento.Month, Nascimento.Year);
        }
    }
    internal class Readonly
    {
        public static void Executar()
        {
            var novoCLiente = new Cliente("Rafaela Martins",
                new DateTime(2004,04,14));

            Console.WriteLine(novoCLiente.Nome);
            Console.WriteLine(novoCLiente.GetDataDeNascimento());
        }
    }
}
