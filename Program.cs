namespace ex004
{
    class Program
    {
        static void Main(string[] args)
        {
            const int totalNumeros = 6;
            int[] numeros = new int[totalNumeros];
            List<int> pares = new();
            List<int> impares = new();

            Console.WriteLine("Separador de numeros pares e impares");
            Console.WriteLine();

            for (int i = 0; i < totalNumeros; i++)
            {
                numeros[i] = LerNumero(i + 1);

                if (numeros[i] % 2 == 0)
                {
                    pares.Add(numeros[i]);
                }
                else
                {
                    impares.Add(numeros[i]);
                }
            }

            Console.WriteLine();
            ExibirLista("Numeros digitados", numeros);
            ExibirLista("Numeros pares", pares);
            ExibirLista("Numeros impares", impares);
        }

        static int LerNumero(int posicao)
        {
            while (true)
            {
                Console.Write($"Digite o {posicao}o numero: ");

                if (int.TryParse(Console.ReadLine(), out int numero))
                {
                    return numero;
                }

                Console.WriteLine("Informe um numero inteiro valido.");
            }
        }

        static void ExibirLista(string titulo, IEnumerable<int> numeros)
        {
            Console.WriteLine($"{titulo}:");
            Console.WriteLine(string.Join(", ", numeros));
            Console.WriteLine();
        }
    }
}
