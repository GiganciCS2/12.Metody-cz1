namespace zadanie3;

class Program
{
    static void Main(string[] args)
    {

        int szerokosc, wysokosc;
        string znak;
        Console.WriteLine("Podaj szerokosc:");
        szerokosc = int.TryParse(Console.ReadLine(), out szerokosc) ? szerokosc : 0;

        Console.WriteLine("Podaj wysokosc:");
        wysokosc = int.TryParse(Console.ReadLine(), out wysokosc) ? wysokosc : 0;

        Console.WriteLine("Podaj znak do narysowania");
        znak = Console.ReadLine() ?? "";

        Rysuj(szerokosc, wysokosc, znak);

        Console.WriteLine();

        Rysuj(wysokosc, szerokosc, znak);

        Console.ReadKey();
    }

    static void Rysuj(int szer, int wys, string znak)
    {
        for (int i = 0; i < wys; i++)
        {
            for (int j = 0; j < szer; j++)
            {
                Console.Write(znak);
            }
            Console.WriteLine();
        }
    }
}
