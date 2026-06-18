namespace Lista01;

public class AtividadesSistemas
{
    // 19. Simulação de movimentação de caixa
    public static void Atividade19()
    {
        Console.Write("Informe o saldo inicial: ");
        double saldo = double.Parse(Console.ReadLine()!);

        int opcao;

        do
        {
            Console.WriteLine();
            Console.WriteLine("1 - Entrada de dinheiro");
            Console.WriteLine("2 - Saída de dinheiro");
            Console.WriteLine("3 - Encerrar");
            Console.Write("Escolha a operação: ");
            opcao = int.Parse(Console.ReadLine()!);

            if (opcao == 1)
            {
                Console.Write("Informe o valor da movimentação: ");
                double valor = double.Parse(Console.ReadLine()!);
                saldo += valor;
                Console.WriteLine($"Entrada registrada. Saldo atual: R$ {saldo}");
            }
            else if (opcao == 2)
            {
                Console.Write("Informe o valor da movimentação: ");
                double valor = double.Parse(Console.ReadLine()!);

                if (valor > saldo)
                {
                    Console.WriteLine("Saldo insuficiente.");
                }
                else
                {
                    saldo -= valor;
                    Console.WriteLine($"Saída registrada. Saldo atual: R$ {saldo}");
                }
            }
            else if (opcao == 3)
            {
                Console.WriteLine($"Saldo final: R$ {saldo}");
            }

        } while (opcao != 3);
    }

    // 20. Controle simples de estoque
    public static void Atividade20()
    {
        Console.Write("Informe a quantidade inicial em estoque: ");
        int estoque = int.Parse(Console.ReadLine()!);

        int opcao;

        do
        {
            Console.WriteLine();
            Console.WriteLine("1 - Entrada de produtos");
            Console.WriteLine("2 - Saída de produtos");
            Console.WriteLine("3 - Consultar estoque");
            Console.WriteLine("4 - Encerrar");
            Console.Write("Escolha a operação: ");
            opcao = int.Parse(Console.ReadLine()!);

            if (opcao == 1)
            {
                Console.Write("Informe a quantidade movimentada: ");
                int quantidade = int.Parse(Console.ReadLine()!);
                estoque += quantidade;
                Console.WriteLine($"Entrada registrada. Estoque atual: {estoque}");
            }
            else if (opcao == 2)
            {
                Console.Write("Informe a quantidade movimentada: ");
                int quantidade = int.Parse(Console.ReadLine()!);

                if (quantidade > estoque)
                {
                    Console.WriteLine("Quantidade insuficiente em estoque.");
                }
                else
                {
                    estoque -= quantidade;
                    Console.WriteLine($"Saída registrada. Estoque atual: {estoque}");
                }
            }
            else if (opcao == 3)
            {
                Console.WriteLine($"Estoque atual: {estoque}");
            }
            else if (opcao == 4)
            {
                Console.WriteLine($"Estoque final: {estoque}");
            }

        } while (opcao != 4);
    }
}
