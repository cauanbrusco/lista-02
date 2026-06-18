namespace Lista01;

public class AtividadesRepeticao
{
    // 11. Contagem progressiva
    public static void Atividade11()
    {
        Console.Write("Informe o número final da contagem: ");
        int numeroFinal = int.Parse(Console.ReadLine()!);

        for (int i = 1; i <= numeroFinal; i++)
        {
            Console.WriteLine(i);
        }
    }

    // 12. Contagem regressiva
    public static void Atividade12()
    {
        Console.Write("Informe o número inicial da contagem regressiva: ");
        int numeroInicial = int.Parse(Console.ReadLine()!);

        for (int i = numeroInicial; i >= 0; i--)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("Fim da contagem.");
    }

    // 13. Tabuada de um número
    public static void Atividade13()
    {
        Console.Write("Informe o número da tabuada: ");
        int numero = int.Parse(Console.ReadLine()!);

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
        }
    }

    // 14. Soma e média de cinco valores
    public static void Atividade14()
    {
        double soma = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Informe um valor: ");
            double valor = double.Parse(Console.ReadLine()!);
            soma += valor;
        }

        double media = soma / 5;

        Console.WriteLine($"Soma dos valores: {soma}");
        Console.WriteLine($"Média dos valores: {media}");
    }

    // 15. Relatório de números positivos, negativos e zero
    public static void Atividade15()
    {
        int positivos = 0;
        int negativos = 0;
        int zeros = 0;

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Informe um número: ");
            int numero = int.Parse(Console.ReadLine()!);

            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                zeros++;
            }
        }

        Console.WriteLine($"Quantidade de positivos: {positivos}");
        Console.WriteLine($"Quantidade de negativos: {negativos}");
        Console.WriteLine($"Quantidade de zeros: {zeros}");
    }

    // 16. Controle de acesso por senha numérica
    public static void Atividade16()
    {
        int senhaCorreta = 1234;
        int senhaInformada;

        Console.Write("Informe a senha: ");
        senhaInformada = int.Parse(Console.ReadLine()!);

        while (senhaInformada != senhaCorreta)
        {
            Console.WriteLine("Senha incorreta. Tente novamente.");
            Console.Write("Informe a senha: ");
            senhaInformada = int.Parse(Console.ReadLine()!);
        }

        Console.WriteLine("Acesso permitido.");
    }

    // 17. Validação de nota
    public static void Atividade17()
    {
        double nota;

        Console.Write("Informe uma nota de 0 a 10: ");
        nota = double.Parse(Console.ReadLine()!);

        while (nota < 0 || nota > 10)
        {
            Console.WriteLine("Nota inválida. Informe novamente.");
            Console.Write("Informe uma nota de 0 a 10: ");
            nota = double.Parse(Console.ReadLine()!);
        }

        Console.WriteLine($"Nota registrada: {nota}");
    }

    // 18. Tempo total de atendimento
    public static void Atividade18()
    {
        Console.Write("Informe a quantidade de clientes atendidos: ");
        int quantidade = int.Parse(Console.ReadLine()!);

        double tempoTotal = 0;

        for (int i = 0; i < quantidade; i++)
        {
            Console.Write("Informe o tempo do atendimento: ");
            double tempo = double.Parse(Console.ReadLine()!);
            tempoTotal += tempo;
        }

        double tempoMedio = tempoTotal / quantidade;

        Console.WriteLine($"Tempo total de atendimento: {tempoTotal} minutos");
        Console.WriteLine($"Tempo médio por cliente: {tempoMedio} minutos");
    }
}
