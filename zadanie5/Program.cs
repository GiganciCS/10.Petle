namespace zadanie5;

class Program
{
    static void Main(string[] args)
    {
        for (int i = 1; i <= 20; i++)
        {
            if (i % 3 == 0)
            {
                continue; // Pominięcie wypisania
            }
            if (i > 15)
            {
                break; // Przerwanie pętli
            }
            Console.WriteLine(i);
        }
        Console.WriteLine("Koniec programu.");

    }
}
