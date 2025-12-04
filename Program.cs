 using System.Reflection;
using System.Runtime.InteropServices;
using AULA_04_12;
// double valorIngresso = 100;

// Ingresso ingressocomum = new Ingresso(valorIngresso);
// IngressoVip ingressoVIP = new IngressoVip(valorIngresso);

// ingressocomum.ImprimirValor();
// ingressoVIP.ImprimirValor();

// ATT 1

// Aluno aluno1 = new Aluno();
// Console.WriteLine("Digite o nome do aluno:");
// aluno1.Nome = Console.ReadLine();
// Console.WriteLine("Digite a idade do aluno:");
// aluno1.Idade = int.Parse(Console.ReadLine());
// Console.WriteLine("Digite a nota do aluno:");
// aluno1.Nota = double.Parse(Console.ReadLine());

// Aluno aluno2 = new Aluno();
// Console.WriteLine("Digite o nome do aluno:");
// aluno2.Nome = Console.ReadLine();
// Console.WriteLine("Digite a idade do aluno:");
// aluno2.Idade = int.Parse(Console.ReadLine());
// Console.WriteLine("Digite a nota do aluno:");
// aluno2.Nota = double.Parse(Console.ReadLine());

// aluno1.AvaliarAluno();
// aluno2.AvaliarAluno();

// ATT 2
Carro carro1 = new Carro();
Console.WriteLine("Digite a marca do carro:");
carro1.Marca = Console.ReadLine();
Console.WriteLine("Digite o modelo do carro:");
carro1.Modelo = Console.ReadLine();
Console.WriteLine("Digite a velocidade atual do carro:");
carro1.VelocidadeAtual = double.Parse(Console.ReadLine());
carro1.Acelerar(carro1.VelocidadeAtual);
carro1.Frear(carro1.VelocidadeAtual);

