using CursoCSharp.Fundamentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.ClassesEMetodos
{
    public enum Genero{Acao, Aventura, Terror, Animacao, Comedia}
    public class Filme 
    {
        public string Titulo;
        public Genero GeneroDofilme;
    }

    internal class ExemploEnum
    {
        public static void Executar()
        {
            int id = (int)Genero.Animacao;
            Console.WriteLine(id);

            var filmeParaFamilia = new Filme();
            filmeParaFamilia.Titulo = "Sharknado 17";
            filmeParaFamilia.GeneroDofilme = Genero.Comedia;

            Console.WriteLine("{0} è {1}!", filmeParaFamilia.Titulo, filmeParaFamilia.GeneroDofilme);
        }
    }
}
