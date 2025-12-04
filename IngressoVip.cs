using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_04_12
{
    public class IngressoVip : Ingresso
    {

        public IngressoVip(double valor) : base(valor)
        {
            Valor += 10;
        }

        public override void ImprimirValor()
        {
            Console.WriteLine("O valor do ingresso VIP é " + Valor);
        }
    }
}