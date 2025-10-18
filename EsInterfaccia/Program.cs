namespace EsInterfaccia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDado[] dadi = new IDado[5];
            dadi[0] = new DadoNormale();
            dadi[1] = new DadoTruccato(6, 50);
            dadi[2] = new DadoNormale();
            dadi[3] = new DadoTruccato(6, 70);
            dadi[4] = new DadoTruccato(6,30);
            foreach (IDado dado in dadi)
            {
                Console.WriteLine(dado.Lancio());
            }
        }
    }
}
