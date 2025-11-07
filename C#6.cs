using System;

class Program {
    static void Main() {
        int minutos;
        double valor = 50.00;

        Console.Write("Digite a quantidade de minutos usados: ");
        minutos = int.Parse(Console.ReadLine());

        if (minutos > 100) {
            valor += (minutos - 100) * 2.0;
        }

        Console.WriteLine("Valor a pagar: R$ " + valor.ToString("F2"));
    }
}