using System;

class ProgramaDivisao
{
    static void Main()
    {
        Console.WriteLine("Digite o primeiro número:");
        double numero1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite o segundo número:");
        double numero2 = Convert.ToDouble(Console.ReadLine());

        if (numero2 != 0)
        {
            double resultado = numero1 / numero2;
            Console.WriteLine($"Resultado da divisão: {resultado}");
        }
        else
        {
            Console.WriteLine("Erro: Não é possível dividir por zero.");
        }
    }
}
