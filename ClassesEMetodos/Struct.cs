using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CursoCSharp.ClassesEMetodos
{
    interface Ponto
    {
        void MoverNaDiagonal(int delta);
    }
    struct Coordenada: Ponto
    {
        public int X;
        public int Y;

        public Coordenada(int x, int y)
        {
        
        X = x;
        Y = y;
        }
       public void MoverNaDiagonal(int delta)
        {
            X += delta;
            Y += delta;
        }

    }


    class ExemploStruct
    {
        public static void Executar()
        {
            Coordenada CoordenadaInial;
            CoordenadaInial.X = 2;
            CoordenadaInial.Y = 2;

            Console.WriteLine("Coordenadas Inicial:");
            Console.WriteLine("X = {0}", CoordenadaInial.X);
            Console.WriteLine("Y = {0}", CoordenadaInial.Y);

            var CoordenadaFinal = new Coordenada(x: 9, y: 1);
            CoordenadaFinal.MoverNaDiagonal(10);

            Console.WriteLine("Coordenada Final:");
            Console.WriteLine("X = {0}", CoordenadaFinal.X);
            Console.WriteLine("Y = {0}", CoordenadaFinal.Y);
         


        }
    }
}
