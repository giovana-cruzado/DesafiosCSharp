using System;

namespace Desafio2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculadora de Índice de Massa Corporal (IMC)");

            Console.Write("Digite seu peso em quilogramas (ex: 70,5): ");
            double peso = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite sua altura em metros (ex: 1,75): ");
            double altura = Convert.ToDouble(Console.ReadLine());

            double imc = peso / (altura * altura);

            Console.WriteLine($"Seu IMC é: {imc:F2}");

            if (imc < 18.5)
            {
                Console.WriteLine("Classificação: Abaixo do peso");
            }
            else if (imc >= 18.5 && imc < 24.9)
            {
                Console.WriteLine("Classificação: Peso normal");
            }
            else if (imc >= 25 && imc < 29.9)
            {
                Console.WriteLine("Classificação: Sobrepeso");
            }
            else if (imc >= 30 && imc < 34.9)
            {
                Console.WriteLine("Classificação: Obesidade Grau I");
            }
            else if (imc >= 35 && imc < 39.9)
            {
                Console.WriteLine("Classificação: Obesidade Grau II");
            }
            else
            {
                Console.WriteLine("Classificação: Obesidade Grau III");
            }
        }
    }
}
