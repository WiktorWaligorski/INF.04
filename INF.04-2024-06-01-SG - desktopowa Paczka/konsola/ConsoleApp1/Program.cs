namespace ConsoleApp1
{
    internal class Program
    {
        public static void GenerateArray()
        {
            bool[] array = new bool[101];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = true;
            }


            Eratostenes(array);

        }

        static public void Eratostenes(bool[] array)
        {
            for (int i = 2; i < Math.Sqrt(101); i++)
            {
                if (array[i])
                {
                    for (int j = 2; j * i < 101; j++)
                    {
                        array[j * i] = false;
                    }
                }
            }

            for (int i = 2; i < array.Length; i++)
            {
                if (array[i])
                {
                    Console.WriteLine("Kolejna liczba pierwsza: " + i);
                }
            }
        }



        static void Main(string[] args)
        {
            GenerateArray();
        }
    }
}
