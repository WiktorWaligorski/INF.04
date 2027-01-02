namespace ConsoleApp1
{
    internal class Program
    {

        static void SortArray(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array.Length; j++)
                {
                    if (array[i] < array[j])
                    {
                        int temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;
                    }
                }
            }
        }

        public static int[] GenerateArray()
        {
            int[] array = new int[100];

            Random rand = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                int randomNumber = rand.Next(1, 1001);
                array[i] = randomNumber;
            }

            return array;
        }

        public static void PrintArray(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i] + " ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            int[] array = GenerateArray();
            SortArray(array);
            PrintArray(array);
        }
    }
}
