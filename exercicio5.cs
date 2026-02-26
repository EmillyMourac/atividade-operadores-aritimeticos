public static class Exercicio5
{
    public static void Executar()
    {
        
    {
      {
        Console.Write("Valor da venda: ");
        double valorVenda = double.Parse(Console.ReadLine()!);

        Console.Write("Quantidade: ");
        int quantidade = int.Parse(Console.ReadLine()!);

        Console.Write("Percentual de comissão (%): ");
        double percentualComissao = double.Parse(Console.ReadLine()!);

        Console.Write("Salario fixo: ");
        double salarioFixo = double.Parse(Console.ReadLine()!);

        // Cálculos corretos
        double totalVendido = valorVenda * quantidade;
        double comissao = totalVendido * (percentualComissao / 100);
        double totalReceber = salarioFixo + comissao;

        Console.WriteLine($"Resumo do Fechamento:"); 
        Console.WriteLine($"Total vendido: R$ {totalVendido:F2}");
        Console.WriteLine($"Comissão: R$ {comissao:F2}");
        Console.WriteLine($"Total a receber: R$ {totalReceber:F2}");
      }  
    }

    }
}