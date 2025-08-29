namespace rozgrzewka;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj wartość, do której mam sumować");
        int liczba = int.TryParse(Console.ReadLine(), out liczba) ? liczba : 0;
        int suma = 0;
        for (int i = 1; i < liczba; i++)
        {
            suma += i;
        }
        Console.WriteLine("Wynik: " + suma);

    }
}

