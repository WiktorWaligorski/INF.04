namespace ConsoleApp1
{

    public class Notatka
    {
        private static int licznik = 0;
        private int Id { get; set; }
        protected string Tytul { get; set; }
        protected string Tresc { get; set; }

        public Notatka(string tytul, string tresc)
        {
            licznik++;
            Id = licznik;
            Tytul = tytul;
            Tresc = tresc;
        }

        public void Wyswietl()
        {
            Console.WriteLine($"{Tytul}: {Tresc}");
        }

        public void Diagnostyczna()
        {
            Console.WriteLine($"Id: {Id}; Tytul: {Tytul}; Tresc: {Tresc}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Notatka not1 = new Notatka("Zakupy", "Kupić mleko i chleb");
            Notatka not2 = new Notatka("Praca", "Zrobić raport do końca dnia");
            not1.Wyswietl();
            not2.Wyswietl();
            not1.Diagnostyczna();
            not2.Diagnostyczna();
        }
    }
}
