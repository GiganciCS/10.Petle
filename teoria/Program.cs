namespace teoria;

class Program
{
    static void Main(string[] args)
    {
        int a = 5;

        while (a > 2)
        {
            Console.WriteLine("Hello!");
            a--;
        }


        int i = 0;
        while (i < 10)
        {
            Console.WriteLine(i);
            i++;
        }
        Console.ReadKey();



        int b = 5;
        do
        {
            Console.WriteLine("Hello!");
            b--;
        }
        while (b > 2);

        string odpowiedz;
        do
        {
            Console.WriteLine($"Czas: {DateTime.Now}");
            Console.WriteLine("Ponownie pokazać aktualny czas? (t/n)");
            odpowiedz = Console.ReadLine();
        }
        while (odpowiedz != "n");


        int a = 0;
        do
        {
            a++;
            if (a == 5)
            {
                break;
                // GDY ZMIENNA a BĘDZIE RÓWNA 5, PRZERYWAMY DZIAŁANIE PĘTLI (choć w warunku mamy "true", czyli nieskończoną pętlę)
            }
            Console.WriteLine(a);
        } while (true);
        Console.ReadKey();


        for (int i = 1; i <= 8; i++)
        {
            if (i == 5)
                continue;
                // GDY ZMIENNA i BĘDZIE RÓWNA 5, POMIJAMY WYKONANIE DALSZYCH INSTRUKCJI DLA TEGO KROKU (wyświetlenie wartości zmiennej i -> "Console.WriteLine(i)"). Pętla jednak nie kończy działania, a wartość iteratora i rośnie o jeden i dalej pętla działa.
            Console.WriteLine(i);
        }
        Console.ReadKey();


    }
}


