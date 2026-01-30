namespace rozgrzewka;

class Program
{
    static void Main(string[] args)
    {
        string[] tablicaImion = { "Adam", "Hania", "Igor", "Paweł", "Teodor" };

        Random maszynaLosujaca = new Random();
        int wylosowanaLiczba = maszynaLosujaca.Next(0, tablicaImion.Length);

        Random generatorPogromuUcznia = new Random();
        int losUcznia = generatorPogromuUcznia.Next(0, 2);

        string pogromOrNot = losUcznia == 1 ? "Tak :(" : "Nie, jupi...";

        Console.WriteLine("Wybrana osoba: " + tablicaImion[wylosowanaLiczba] + "\nCzy jest pytana? " + pogromOrNot);
        Console.ReadKey();

        double x = 5;
        double y = 2;
        double wynik = Math.Pow(x, y); // Spodziewany wynik to 25, bo 5^2
    

    }
}
