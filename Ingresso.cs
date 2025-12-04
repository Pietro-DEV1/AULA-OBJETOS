using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_04_12
{

    public class Ingresso
    {
        public double Valor { get; set; }


        public Ingresso(double valor)
        {
            Valor = valor;
        }

        public virtual void ImprimirValor()
        {
            Console.WriteLine("O valor do ingresso normal é " + Valor);
        }
    }
}
