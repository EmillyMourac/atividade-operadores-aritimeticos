public static class Exercicio4
{
    public static void Executar()
    {
        
    {
      {
       Console.Write("Digite o valor de x: ");
        int x = int.Parse(Console.ReadLine()!);

        Console.Write("Digite o valor de y: ");
        int y = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Antes da troca:");
        Console.WriteLine($"x = {x}");
        Console.WriteLine($"y = {y}");

        int temp = x;
        x = y;
        y = temp;

        Console.WriteLine("Depois da troca:");
        Console.WriteLine($"x = {x}");
        Console.WriteLine($"y = {y}");
      }  
    }

    }
}