using System;

//namespace organiza nosso código
namespace CalculadoraSimples
{
    class pogram
    {
        static void Main(string[] args)
        {
            // Exibe mensagem no console
            Console.WriteLine("-----Calculadora SENAI -----");

            Console.WriteLine("Digite o primeiro número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            // Realiza a soma e exiba o resultado
             Console.WriteLine("Digite o segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double soma = num1 + num2;
            Console.WriteLine($"O resultado da some é {soma}");

        }
    }
}
