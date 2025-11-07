using System;

class Program {
    static void Main() {
        int codigo;
        string idaVolta;
        double preco = 0, total = 0;

        Console.WriteLine("Códigos:");
        Console.WriteLine("1 - Morros (R$120)");
        Console.WriteLine("2 - Barreirinhas (R$200)");
        Console.WriteLine("3 - Bacabeira (R$50)");
        Console.WriteLine("4 - Rosário (R$80)");

        Console.Write("Digite o código do destino: ");
        codigo = int.Parse(Console.ReadLine());

        if (codigo == 1) preco = 120;
        else if (codigo == 2) preco = 200;
        else if (codigo == 3) preco = 50;
        else if (codigo == 4) preco = 80;
        else {
            Console.WriteLine("Código inválido!");
            return;
        }

        Console.Write("A passagem é de ida e volta? (s/n): ");
        idaVolta = Console.ReadLine();

        if (idaVolta == "s" || idaVolta == "S") {
            total = preco * 2 * 0.9; // 10% de desconto
        } else {
            total = preco;
        }

        Console.WriteLine("Total a pagar: R$ " + total.ToString("F2"));
    }
}