namespace ConsoleApp1
{
    internal class Program
    {
        static public int Euklides(int a, int b)
        {
            while (a != b)
            {
                if (a > b)
                {
                    a = a - b;
                }
                else
                {
                    b = b - a;
                }
            }

            return a;
        }

        static void Main(string[] args)
        {
            int a, b;
            Console.Write("Podaj pierwszą liczbę: ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Podaj drugą liczbę: ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"najwyższy wspólny dzielnik {a} i {b}: {Euklides(a, b)}");
        }
    }
}
