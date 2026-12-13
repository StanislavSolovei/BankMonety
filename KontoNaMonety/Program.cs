using System.Globalization;

namespace KontoNaMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            // TYTUŁ
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("============================================");
            Console.WriteLine("           BANK GROSZ DO GROSZA");
            Console.WriteLine("============================================");
            Console.ResetColor();

            Console.WriteLine();

            // TWORZENIE KONTA
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========== TWORZENIE KONTA ==========");
            Console.ResetColor();

            string wlasciciel = "Stanislav";

            KontoBankowe pusteKonto = new KontoBankowe(wlasciciel, 0);
            KontoBankowe drugieKonto = new KontoBankowe("Test", 0);
            Bankomat bankomat = new Bankomat();
            Wplatomat wplatomat = new Wplatomat();

            Console.WriteLine();

            // WPŁATY
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========== WPŁATY ==========");
            Console.ResetColor();

            Console.WriteLine("Wplata pojedynczej monety:");
            pusteKonto.Wplata(5);

            Console.WriteLine();
            Console.WriteLine("Wplata wielu monet:");
            pusteKonto.WplataWiele("2, 1, 0.50, 0.20");

            Console.WriteLine();

            // INFORMACJE O KONCIE
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========== INFORMACJE O KONCIE ==========");
            Console.ResetColor();

            pusteKonto.WyswietliInformacje();
            Console.WriteLine("========= INFORMACJE O DRUGIM KONCIE ==========");
            drugieKonto.WyswietliInformacje();

            Console.WriteLine();

            // HISTORIA
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========== HISTORIA OPERACJI ==========");
            Console.ResetColor();

            pusteKonto.WyswietlHistorie();

            Console.WriteLine();

            // ŁADOWANIE BANKOMATU
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== ŁADOWANIE BANKOMATU ==========");
            Console.ResetColor();

            bankomat.ZaladujMonety(5, 1);
            bankomat.ZaladujMonety(5, 3);
            bankomat.ZaladujMonety(2, 3);
            bankomat.ZaladujMonety(1, 5);

            Console.WriteLine();

            // ŁADOWANIE WPŁATOMATU
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== ŁADOWANIE WPŁATOMATU ==========");
            Console.ResetColor();

            wplatomat.ZaladujMonety(5, 1);
            wplatomat.ZaladujMonety(2, 2);
            wplatomat.ZaladujMonety(1, 3);

            // STAN BANKOMATU
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========== STAN BANKOMATU ==========");
            Console.ResetColor();

            bankomat.WyswietlStan();

            Console.WriteLine();

            // UDANA WYPŁATA
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========== UDANA WYPŁATA ==========");
            Console.ResetColor();

            bankomat.Wyplac(pusteKonto, 7);

            Console.WriteLine();

            // NIEUDANA WYPŁATA - BRAK ŚRODKÓW
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("========== BRAK ŚRODKÓW ==========");
            Console.ResetColor();

            bankomat.Wyplac(pusteKonto, 5);

            Console.WriteLine();

            // WPŁATA DODATKOWYCH ŚRODKÓW
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("========== DODATKOWA WPŁATA ==========");
            Console.ResetColor();

            pusteKonto.Wplata(5);

            Console.WriteLine();

            // NIEUDANA WYPŁATA - BRAK NOMINAŁÓW
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("========== BRAK ODPOWIEDNICH MONET ==========");
            Console.ResetColor();

            bankomat.Wyplac(pusteKonto, 0.30m);

            Console.WriteLine();

            // KOŃCOWY STAN KONTA
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== KOŃCOWY STAN KONTA ==========");
            Console.ResetColor();

            pusteKonto.WyswietliInformacje();
            Console.WriteLine($"Suma wpłat: {pusteKonto.ObliczSumeWplat()} PLN");
            Console.WriteLine($"Najwieksza wplata: {pusteKonto.ZnajdzNajwiekszaWplate()} PLN");
            // Metody dla drugiego konta + potwierdzienie że pracują poprawnie dwa nowe metoda Suma wpłat i Największa wpłata
            Console.WriteLine("========= DRUGIE KONTO =========");
            Console.WriteLine($"Suma wpłat: {drugieKonto.ObliczSumeWplat()} PLN");
            Console.WriteLine($"Najwieksza wplata: {drugieKonto.ZnajdzNajwiekszaWplate()} PLN");

            Console.WriteLine();

            // KOŃCOWY STAN BANKOMATU
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== KOŃCOWY STAN BANKOMATU ==========");
            Console.ResetColor();

            bankomat.WyswietlStan();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== KOŃCOWY STAN WPŁATOMATU ==========");
            Console.ResetColor();

            wplatomat.WyswietlStan();

            // KOŃCOWA HISTORIA WPŁAT
            Console.WriteLine("========== KOŃCOWA HISTORIA WPŁAT ==========");
            pusteKonto.WyswietlHistorie();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("============================================");
            Console.WriteLine("       DZIĘKUJEMY ZA SKORZYSTANIE Z BANKU!");
            Console.WriteLine("============================================");
            Console.ResetColor();
        }
    }
}


// Konto bankowe i bankomat mają oddzielne salda.
// Saldo konta należy do konkretnego użytkownika,
// natomiast monety w bankomacie tworzą wspólny zasób,
// z którego mogą korzystać wszyscy użytkownicy.
// Saldo konta może być niższe niż suma wpłat,
// ponieważ wypłaty zmniejszają saldo,
// ale nie zmieniają historii dokonanych wpłat.
// Wypłata jest możliwa tylko wtedy, gdy użytkownik
// ma wystarczające środki na koncie, a bankomat
// posiada wystarczającą ilość odpowiednich monet.
