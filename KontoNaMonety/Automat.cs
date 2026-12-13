using System;
using System.Collections.Generic;
using System.Text;

namespace KontoNaMonety
{
    internal abstract class Automat
    {
        protected int[] iloscMonet;

        private int[] maxMonet = { 2, 5, 10, 20, 50, 100 };

        private string nazwa;

        public Automat(string nazwa)
        {
            this.nazwa = nazwa;
            iloscMonet = new int[Nominaly.ListaNominalow.Length];
        }
        private int SprawdzWolneMiejsce(int indeks)
        {
            return maxMonet[indeks] - iloscMonet[indeks];
        }

        public void ZaladujMonety(decimal nominal, int ilosc)
        {
            bool znalezionoNominal = false;

            if (ilosc <= 0)
            {
                Console.WriteLine("Nie można załadować ujemnej ilości monet lub zera!");
                return;
            }

            for (int i = 0; i < Nominaly.ListaNominalow.Length; i++)
            {
                if (nominal == Nominaly.ListaNominalow[i])
                {
                    znalezionoNominal = true;
                    int wolneMiejsce = SprawdzWolneMiejsce(i);
                    int przyjeteMonety = Math.Min(ilosc, wolneMiejsce);
                    int niePomiesciloSie = ilosc - przyjeteMonety;
                    iloscMonet[i] += przyjeteMonety;
                    if(przyjeteMonety < ilosc)
                    {
                        Console.WriteLine($"Nie można załadować {ilosc} monet o nominale: {nominal} PLN. Maksymalna pojemność to {maxMonet[i]} monet. Załadowano tylko {przyjeteMonety} monet. Nie załadowano {niePomiesciloSie} monet.");
                    }
                    else
                    {
                        Console.WriteLine($"Załadowano {przyjeteMonety} monet o nominale: {nominal} PLN");
                    }
                }
            }
            if (znalezionoNominal == false)
            {
                Console.WriteLine($"Nie ma takiego nominalu: {nominal} PLN");
            }
        }
        public void WyswietlStan()
        {
            decimal suma = 0;

            for (int i = 0; i < Nominaly.ListaNominalow.Length; i++)
            {
                suma += Nominaly.ListaNominalow[i] * iloscMonet[i];
                Console.WriteLine($"Monet o nominale {Nominaly.ListaNominalow[i]} PLN: {iloscMonet[i]}");
            }
            Console.WriteLine($"Stan {nazwa}: {suma} PLN");
        }
    }
}
