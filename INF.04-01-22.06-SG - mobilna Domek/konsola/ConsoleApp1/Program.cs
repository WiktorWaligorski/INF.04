using System.Linq.Expressions;

namespace ConsoleApp1
{
    internal class Program
    {
        static public int[] GenerateArray()
        {
            Random random = new Random();
            int[] array = new int[101];
            for (int i = 0; i < array.Length - 1; i++)
            {
                array[i] = random.Next(1, 101);
            }
            return array;
        }

        static public int SearchArray(int[] array, int x)
        {
            array[100] = x;
            int SearchedIndex = 0;
            while (array[SearchedIndex] != x)
            {
                SearchedIndex++;
            }
            foreach (var element in array.SkipLast(1))
            {
                Console.Write($"{element}, ");
            }
            Console.WriteLine();

            if (SearchedIndex == 100)
            {
                Console.WriteLine("Nie znaleziono elementu, przeszukiwanie zatrzymało się na wartowniku");
            }
            else
            {
                Console.WriteLine($"szukana liczba znajduje się pod indeksem {SearchedIndex}");
            }

            return SearchedIndex;

        }

        static void Main(string[] args)
        {
            int[] Array = GenerateArray();

            Console.Write("Podaj szukaną liczbę: ");
            int x = int.Parse(Console.ReadLine());
            SearchArray(Array, x);      


        }
    }
}
