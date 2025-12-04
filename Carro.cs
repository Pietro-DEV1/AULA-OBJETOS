using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_04_12
{
    public class Carro
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public double VelocidadeAtual { get; set; }


        public void Acelerar(double VelocidadeAtual)
        {
            VelocidadeAtual += 10;
            Console.WriteLine($"O carro acelerou. Velocidade atual: {VelocidadeAtual} km/h");
        }

        public void Frear(double VelocidadeAtual)
        {
            VelocidadeAtual -= 10;
            if (VelocidadeAtual < 0)
            {
                VelocidadeAtual = 0;
            }
            Console.WriteLine($"O carro freou. Velocidade atual: {VelocidadeAtual} km/h");
        }
    }
}