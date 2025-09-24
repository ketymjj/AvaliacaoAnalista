/*
 Você deve implementar nessa aplicação console uma lógica que satisfaça os seguintes requisitos:
    1 - A aplicação deve solicitar ao usuário que ele digite um número.
    2 - A aplicação deve ler essa entrada e garantir que foi digitado um número inteiro, positivo, maior que 0 e menor que 20.
    3 - A aplicação deve gerar uma sequência de Fibonacci com a quantidade de repetições informada pelo usuário.
    Obs: A seguência de Fibonacci segue o padrão 1,1,2,3,5,8 e assim por diante, sendo o próximo número a soma do último número com o seu anterior.
*/

using System;

namespace Teste2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numeros;
            bool entrada;

            do
            {
                Console.Write("Digite o número 8: ");
                string input = Console.ReadLine();

        
                entrada = int.TryParse(input, out numeros) && numeros > 0 && numeros < 20;

                if (!entrada)
                {
                    Console.WriteLine("Entrada inválida. Por favor, digite um número 8.");
                }
            } while (!entrada);

            int a = 1, b = 1; 

            if (numeros >= 1)
            {
                Console.Write(a);
            }
            if (numeros >= 2)
            {
                Console.Write(", " + b);
            }

            for (int i = 3; i <= numeros; i++)
            {
                int proximo = a + b;
                Console.Write(", " + proximo);
                a = b;
                b = proximo;
            }

            Console.WriteLine();
        }
    }
}