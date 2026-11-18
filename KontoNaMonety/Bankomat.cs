using System;
using System.Collections.Generic;
using System.Text;

namespace KontoNaMonety
{
    internal class Bankomat
    {
        private int[] iloscMonet;

        public Bankomat()
        {
            iloscMonet = new int[Nominaly.ListaNominalow.Length];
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
                    iloscMonet[i] += ilosc;
                    Console.WriteLine($"Załadowano {ilosc} monet o nominale: {nominal} PLN");
                }
            }
            if (znalezionoNominal == false) 
            {
                Console.WriteLine($"Nie ma takiego nominalu: {nominal} PLN");
            }
        }

        public void Wyplac(KontoBankowe konto, decimal kwota)
        {
            if (kwota <= 0)
            {
                Console.WriteLine("Nie można wypłacić kwoty ujemnej lub równej 0!");
                return;
            }
            if (konto.Saldo < kwota)
            {
                Console.WriteLine("Nie wystarcza środków na koncie!");
                return;
            }

            int[] wydaneMonety = new int[Nominaly.ListaNominalow.Length];

            decimal pozostalaKwota = kwota;

            for (int i = 0; i < Nominaly.ListaNominalow.Length; i++)
            {
                if (pozostalaKwota >= Nominaly.ListaNominalow[i] && iloscMonet[i] > 0)
                {
                    int mozliweMonety = (int)Math.Floor(pozostalaKwota / Nominaly.ListaNominalow[i]);
                    int doWydania = Math.Min(mozliweMonety, iloscMonet[i]);
                    wydaneMonety[i] = doWydania;
                    pozostalaKwota -= doWydania * Nominaly.ListaNominalow[i];
                }
            }
            if (pozostalaKwota > 0)
            {
                Console.WriteLine($"Bankomat nie może wypłacić dokładnej kwoty: {kwota}");
                return;
            }
            if (konto.Wyplac(kwota) == false)
            {
                return;
            }
            for (int i = 0; i < wydaneMonety.Length; i++)
            {
                iloscMonet[i] -= wydaneMonety[i];

                if (wydaneMonety[i] > 0)
                {
                    Console.WriteLine($"Wydano {wydaneMonety[i]} monet o nominale {Nominaly.ListaNominalow[i]} PLN");
                }
            }
        }
        public void WyswietlStanBankomatu()
        {
            decimal suma = 0;

            for (int i = 0; i < Nominaly.ListaNominalow.Length; i++) 
            {
                suma += Nominaly.ListaNominalow[i] * iloscMonet[i];
                Console.WriteLine($"Monet o nominale {Nominaly.ListaNominalow[i]} PLN: {iloscMonet[i]}");
            }
            Console.WriteLine($"Stan bankomatu: {suma} PLN");
        }
    }
}
