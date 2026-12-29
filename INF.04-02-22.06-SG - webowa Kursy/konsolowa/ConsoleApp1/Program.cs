namespace ConsoleApp1
{
    public class Osoba
    {
        private string imie { get; set; }
        private int id { get; set; }
        public static int licznik { get; set; } = 0;

        public Osoba()
        {
            licznik++;
            imie = "";
            id = 0;
        }

        public Osoba(string imie, int id)
        {
            licznik++;
            this.imie = imie;
            this.id = id;
        }

        public Osoba(Osoba osoba)
        {
            licznik++;
            this.imie = osoba.imie;
            this.id = osoba.id;
        }

        public void Przywitanie(string rozmowca)
        {
            if (imie == "")
            {
                Console.WriteLine("brak danych");
                return;
            }

            Console.WriteLine($"Cześć {rozmowca}, mam na imie {imie}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Osoba osoba1 = new Osoba("Jan", 1);
            osoba1.Przywitanie("Adam");
            Osoba osoba2 = new Osoba(osoba1);
            osoba2.Przywitanie("Ewa");
            Osoba osoba3 = new Osoba();
            osoba3.Przywitanie("Marek");
            Console.WriteLine(Osoba.licznik);
        }
    }
}
