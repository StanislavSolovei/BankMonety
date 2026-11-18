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
            Bankomat bankomat = new Bankomat();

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

            bankomat.ZaladujMonety(5, 2);
            bankomat.ZaladujMonety(2, 3);
            bankomat.ZaladujMonety(1, 5);

            Console.WriteLine();

            // STAN BANKOMATU
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========== STAN BANKOMATU ==========");
            Console.ResetColor();

            bankomat.WyswietlStanBankomatu();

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

            Console.WriteLine();

            // KOŃCOWY STAN BANKOMATU
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========== KOŃCOWY STAN BANKOMATU ==========");
            Console.ResetColor();

            bankomat.WyswietlStanBankomatu();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("============================================");
            Console.WriteLine("       DZIĘKUJEMY ZA SKORZYSTANIE Z BANKU!");
            Console.WriteLine("============================================");
            Console.ResetColor();
        }
    }
}
