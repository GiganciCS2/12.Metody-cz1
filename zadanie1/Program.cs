namespace zadanie1;

class Program
{
    static public float Kalkulator(float a, float b, string operacja)
    {
        float wynik = 0f;
        switch (operacja)
        {
            case "+":
                wynik = a + b;
            break;
            case "-":
                wynik = a - b;
            break;
            case "*":
                wynik = a * b;
            break;
            case "/":
                wynik = (b == 0f) ? b / a : a / b;
            break;
            case "%":
                wynik = a % b;
            break;
        }
        return wynik;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Podaj pierwszą liczbę");
        float liczba1 = float.TryParse(Console.ReadLine(), out liczba1) ? liczba1 : 0f;

        Console.WriteLine("Podaj drugą liczbę");
        float liczba2 = float.TryParse(Console.ReadLine(), out liczba2)  ? liczba2 : 0f;

        Console.WriteLine("Wybierz typ operacji:\n+ : dodawanie\n- : odejmowanie\n* : mnożenie\n/ : dzielenie\n% : modulo (reszta z dzielenia):\n\n");
        string operacja = Console.ReadLine();

        Console.WriteLine($"Wynik działania {liczba1} {operacja} {liczba2} = {Kalkulator(liczba1, liczba2, operacja)}");

    }
}
