using System;
using controleBancario.Model;

namespace controleBancario
{
    class Program
    {
        static void Main(string[] args)
        {
            Cliente cliente = new Cliente { Nome = "Alexandre", CPF = "123.456.789-00" };
            ContaEspecial conta = new ContaEspecial { Titular = cliente, Limite = 500.00 };
            bool rodando = true;

            while (rodando)
            {
                Console.WriteLine($"\n=== BANCO: {conta.Titular.Nome} ===");
                Console.WriteLine($"Saldo em Conta: R$ {conta.Saldo:F2}");
                Console.WriteLine($"Limite Disponivel: R$ {conta.Limite:F2}");
                Console.WriteLine("1 - Depositar");
                Console.WriteLine("2 - Sacar");
                Console.WriteLine("3 - Sair");
                Console.Write("Opcao: ");
                string opcao = Console.ReadLine();

                if (opcao == "1")
                {
                    Console.Write("Valor do deposito: R$ ");
                    if (double.TryParse(Console.ReadLine(), out double valorDep))
                    {
                        conta.Depositar(valorDep);
                        Console.WriteLine("Deposito realizado com sucesso!");
                    }
                }
                else if (opcao == "2")
                {
                    Console.Write("Valor do saque: R$ ");
                    if (double.TryParse(Console.ReadLine(), out double valorSaq))
                    {
                        conta.Sacar(valorSaq);
                        Console.WriteLine("Operacao processada!");
                    }
                }
                else if (opcao == "3")
                {
                    rodando = false;
                }
                else
                {
                    Console.WriteLine("Opcao invalida!");
                }
            }
        }
    }
}