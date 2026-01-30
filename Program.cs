using System.Reflection.Metadata;

namespace rozgrzewka_git;

class Program
{
    static void Main(string[] args)
    {
        // #########################################################################
        // ||                                                                     ||
        // ||     POLECENIE: UZUPEŁNIJ KOD NA PODSTAWIE PONIŻSZEJ INSTRUKCJI      ||
        // ||                                                                     ||
        // ||     Uwaga! Część zadania jest już podana i wymaga uzupełnienia      ||
        // ||                                                                     ||
        // ||     Stwórz 5 zmiennych typu: string, int, float, double, char       ||
        // ||                                                                     ||
        // ||Nadaj im wartości i wyświetl w konsoli za pomocą Console.WriteLine();||
        // ||                                                                     ||
        // #########################################################################

        string imie = "Łucja";
        int wiek = 14;
        float wzrost = 165.0f;
        double konto = 0;
        char literka = 'Ł';



        Console.WriteLine($"Imię: {imie} ");
        Console.WriteLine($"Wiek: {wiek} ");
        Console.WriteLine($"Wzrost: {wzrost}");
        Console.WriteLine($"Stan konta: {konto}");
        Console.WriteLine($"Pierwsza litera imienia: {literka} ");
    }
}
