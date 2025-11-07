using System;

class Program {
    static void Main() {
        string nome1, nome2;
        int idade1, idade2;

        Console.Write("Nome da primeira pessoa: ");
        nome1 = Console.ReadLine();

        Console.Write("Idade da primeira pessoa: ");
        idade1 = int.Parse(Console.ReadLine());

        Console.Write("Nome da segunda pessoa: ");
        nome2 = Console.ReadLine();

        Console.Write("Idade da segunda pessoa: ");
        idade2 = int.Parse(Console.ReadLine());

        double media = (idade1 + idade2) / 2.0;

        Console.WriteLine("A idade média de " + nome1 + " e " + nome2 + " é " + media.ToString("F1"));
    }
}