using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsInterfaccia
{
    internal class DadoNormale : IDado
    {
        public DadoNormale()
        {

        }
        public int Lancio()
        {
            Random random = new Random();
            return random.Next(1, 7);
        }
    }
}
