using System;

class Program {
    static void Main() {
        double peso, altura, imc;

        Console.Write("Digite seu peso (kg): ");
        peso = double.Parse(Console.ReadLine());

        Console.Write("Digite sua altura (m): ");
        altura = double.Parse(Console.ReadLine());

        imc = peso / (altura * altura);

        Console.WriteLine("Seu IMC é: " + imc.ToString("F2"));
    }
}