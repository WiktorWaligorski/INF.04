namespace ConsoleApp1
{
    public class Klasa
    {
        public int[] tablica = new int[10];

        private int maximum(int start)
        {
            int max = start;
            for (int i = start; i < tablica.Length; i++)
            {
                if (tablica[i] > tablica[max])
                {
                    max = i;
                }
            }

            return max;
        }

        public void sort()
        {
            int helper, max;
            for (int i = 0; i < tablica.Length; i++)
            {
                max = maximum(i);
                helper = tablica[i];
                tablica[i] = tablica[max];
                tablica[max] = helper;


            }
        }

        public void displayArray()
        {
            Console.WriteLine("Posortowana tablica: ");
            for (int i = 0; i < tablica.Length; i++)
            {
                Console.WriteLine($"element nr {i}: {tablica[i]}");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Klasa klasa = new Klasa();
            Console.WriteLine("Podaj elementy tablicy");
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"element nr {i+1}: ");
                klasa.tablica[i] = int.Parse(Console.ReadLine());

            }

            klasa.sort();

            klasa.displayArray();
        }
    }
}
