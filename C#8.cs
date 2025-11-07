using System;

class Program {
    static void Main() {
        double glicose;

        Console.Write("Digite a quantidade de glicose (mg/dl): ");
        glicose = double.Parse(Console.ReadLine());

        if (glicose <= 100) {
            Console.WriteLine("Classificação: Normal");
        } else if (glicose <= 140) {
            Console.WriteLine("Classificação: Elevado");
        } else {
            Console.WriteLine("Classificação: Diabetes");
        }
    }
}