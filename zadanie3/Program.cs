namespace zadanie3;

class Program
{
    static void Main(string[] args)
    {
        int i = 1;
        float dlug = 80f;
        float zarobekJanka = 50f;
        float zarobekKarola = 40f;
        float splata = 0f;
        float pozostalo = 0f;
        do
        {
            splata += 0.2f * zarobekJanka + 0.2f * zarobekKarola;
            i++;

            pozostalo = (dlug - splata) > 0 ? (dlug - splata) : 0;
            Console.WriteLine($"Dzień nr {i} ----------------------- \n Suma --- {splata} zł --- \n Pozostało --- {pozostalo} zł --- ");
            Thread.Sleep(2000);
        }
        while (dlug > splata);
        Console.WriteLine($"Dług spłacony po {i} dniach");
        Console.ReadKey();

    }
}


