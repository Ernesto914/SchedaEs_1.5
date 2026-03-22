class Program
{
    static void StampaNumeri(int numero)
    {
        for (int i = 1; i <= numero; i++)
            Console.WriteLine(i);
    }

    static void Main()
    {
        int numero = int.Parse(Console.ReadLine());
        var threadNumero = new Thread(() => { StampaNumeri(numero); });
        threadNumero.Start();
        threadNumero.Join();

        Console.WriteLine("\nFatto");
    }
}