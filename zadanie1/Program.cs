namespace zadanie1;

class Program
{
    static void Main(string[] args)
    {
        int czestotliwosc = 500;
        while (czestotliwosc < 8000)
        {
            Console.Beep(czestotliwosc, 700);
            czestotliwosc += 500;
            Console.WriteLine($"Aktualna częstotliwość: {czestotliwosc}");
        }
    }
}


