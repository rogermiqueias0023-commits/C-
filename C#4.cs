using System;

class Program {
    static void Main() {
        double[] notas = new double[7];
        for (int i = 0; i < 7; i++) {
            Console.Write("Nota " + (i + 1) + ": ");
            notas[i] = double.Parse(Console.ReadLine());
        }

        double media1 = (notas[0] + notas[1] + notas[2]) / 3;
        double media2 = (notas[3] + notas[4] + notas[5]) / 3;
        double mediaFinal = (media1 + media2 + notas[6]) / 3;

        Console.WriteLine("Média final = " + mediaFinal.ToString("F1"));

        if (mediaFinal < 60)
            Console.WriteLine("Conceito: C");
        else if (mediaFinal < 80)
            Console.WriteLine("Conceito: B");
        else
            Console.WriteLine("Conceito: A");
    }
}