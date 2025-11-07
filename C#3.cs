using System;

class Program {
    static void Main() {
        double preco, dinheiro;
        int quantidade;

        Console.Write("Preço do produto: ");
        preco = double.Parse(Console.ReadLine());

        Console.Write("Quantidade comprada: ");
        quantidade = int.Parse(Console.ReadLine());

        Console.Write("Dinheiro recebido: ");
        dinheiro = double.Parse(Console.ReadLine());

        double troco = dinheiro - (preco * quantidade);

        Console.WriteLine("Troco = " + troco.ToString("F2"));
    }
}