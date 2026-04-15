using System;
using System.Collections.Generic;

namespace CNAE
{
    class Program
    {
        static void Main(string[] args)
        {
            var pessoas = new Dictionary<string, int>()
            {
                {"Luis", 22 },
                {"Maria", 18 }
            };

            int opcao = 0;

            while (opcao != 4)
            {
                Console.WriteLine("===============   MENU  ====================");
                Console.WriteLine();
                Console.WriteLine("1 - Adicionar pessoa ");
                Console.WriteLine("2 - Buscar pessoa ");
                Console.WriteLine("3 - Listar todos ");
                Console.WriteLine("4 - Sair ");
                Console.WriteLine();

                Console.Write("Escolha: ");
                opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    Console.Write("Digite o nome: ");
                    string nome = Console.ReadLine();

                    Console.Write("Digite a idade: ");
                    int idade = int.Parse(Console.ReadLine());

                    if (!pessoas.ContainsKey(nome))
                    {
                        pessoas.Add(nome, idade);
                        Console.WriteLine("Pessoa adicionada com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Pessoa já cadastrada");
                    }

                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

                if (opcao == 2)
                {
                    Console.Write("Buscar pessoa: ");
                    string buscar = Console.ReadLine();

                    if (pessoas.ContainsKey(buscar))
                    {
                        Console.WriteLine("Idade: " + pessoas[buscar]);
                    }
                    else
                    {
                        Console.WriteLine("Pessoa não encontrada");
                    }

                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

                if (opcao == 3)
                {
                    Console.WriteLine("Pessoas Cadastradas:");

                    foreach (var item in pessoas)
                    {
                        Console.WriteLine(item.Key + " - " + item.Value);
                    }

                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }
}
