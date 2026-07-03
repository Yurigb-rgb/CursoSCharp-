using System;
using System.Collections;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CursoCSharp.Colocoes
{
    internal class ColecoesArrayList
    {
        public static void Executar() 
        {
            var ArrayList = new ArrayList
            {
                "Palavra",
                3,
                true
            };
            ArrayList.Add(3.14);

            foreach (var item in ArrayList)
            {
                Console.WriteLine("{0} => {1}", item, item.GetType());
            }
    }
}
}
