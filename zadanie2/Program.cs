namespace zadanie2;

class Program
{
    static void Main(string[] args)
    {
        int licznik = 10;
        do
        {
            Console.WriteLine(licznik);
            licznik--;
            Thread.Sleep(1000); 
        }
        while (licznik > 0);
        Console.WriteLine("Start!");
    }
}
