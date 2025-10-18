using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsInterfaccia
{
    internal class DadoTruccato : IDado
    {
        public int FacciaTruccata { get; set; }
        public int PercentualeFaccia { get; set; }
        public DadoTruccato(int facciaTruccata, int percentualeFaccia)
        {
            this.FacciaTruccata = facciaTruccata;
            this.PercentualeFaccia = percentualeFaccia;
        }
        public int Lancio()
        {
            Random random = new Random();
            int lancio = random.Next(1, 101);
            if (lancio <= PercentualeFaccia)
            {
                return FacciaTruccata;
            }
            else
            {
                return random.Next(1, 6);
            }


        }
    }
}
