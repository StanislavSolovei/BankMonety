using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Globalization;
using System.Text;

namespace KontoNaMonety
{
    internal class KontoBankowe
    {
        private decimal _saldo;
        private int _iloscWrzuconych = 0;
        private int _iloscZwroconych = 0;
        private string _wlasciel;
        private string _nrKonta;

        List<Operacja> historia = new List<Operacja>();

        int[] iloscMonet;

        int[] maxMonet = { 2, 5, 10, 20, 50, 100 };

        public decimal Saldo
        {
            get { return _saldo;  }
            set { _saldo = value; }
        }

        public string Wlasciciel
        {
            get { return _wlasciel; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _wlasciel = value;
                } else
                {
                    Console.WriteLine("Błąd: Nazwa właściciela nie może być pusta!");
                }
            }
        }

        public KontoBankowe(string nowyWlasciciel, decimal startoweSaldo)
        {
            _wlasciel = nowyWlasciciel;

            iloscMonet = new int[Nominaly.ListaNominalow.Length];

            if(startoweSaldo < 0)
            {
                Console.WriteLine("Saldo nie może być ujemne!");
            }
            else
            {
                 _saldo = startoweSaldo;
            }

            _nrKonta = GeneratorLiczb(10);

            Console.WriteLine($"Utworzono konto dla: {_wlasciel} z saldem: {_saldo} PLN i numerem konta: {_nrKonta}");
        }

        private string GeneratorLiczb(int dlugosc)
        {
            Random rand = new Random();

            string numer = "";

            for(int i = 0; i < dlugosc; i++)
            {
                int num = rand.Next(0, 9);

                numer += num;
            }

            return numer;
        }

        public bool Wplata(decimal kwota, bool zapiszHistorie = true)
        {
            bool znaleziono = false;

            if (kwota < 0)
            {
                Console.WriteLine("Kwota nie może być ujemna!");
                return false;
            }
            
            for (int i = 0; i < Nominaly.ListaNominalow.Length; i++)
            {
                if(kwota == Nominaly.ListaNominalow[i])
                {
                    if (iloscMonet[i] < maxMonet[i]) 
                    {
                        znaleziono = true;
                        _saldo += kwota;
                        _iloscWrzuconych++;
                        iloscMonet[i]++;
                        Console.WriteLine($"Wrzucono monetę o nominale: {kwota} PLN. Aktualne saldo: {_saldo} PLN");
                        if (zapiszHistorie)
                        {
                            historia.Add(new Operacja { Kwota = kwota, Przyjeta = true });
                        }
                        return true;
                    } else
                    {
                        _iloscZwroconych++;
                        Console.WriteLine($"Nie można wrzucić więcej monet o tym nominale: {Nominaly.ListaNominalow[i]} PLN");
                        if (zapiszHistorie)
                        {
                            historia.Add(new Operacja { Kwota = kwota, Przyjeta = false });
                        }
                        return false;
                    }
                }
            }
            if (znaleziono == false)
            {
                _iloscZwroconych++;
                Console.WriteLine($"Nie ma takiej monety!");
            }
            if (zapiszHistorie)
            {
                historia.Add(new Operacja { Kwota = kwota, Przyjeta = false });
            }
            return false;
        }
        public void WplataWiele(string input)
        {
            string[] monety = input.Split(',');
            decimal sumaPrzyjetych = 0;

            foreach (string moneta in monety)
            {
                if (decimal.TryParse(moneta.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal kwota))
                {
                    if (Wplata(kwota, false))
                    {
                        sumaPrzyjetych += kwota;
                    }
                } else
                {
                    _iloscZwroconych++;
                    Console.WriteLine("To nie jest liczba!");
                    return;
                }
            }
            if (sumaPrzyjetych > 0)
            {
                historia.Add(new Operacja { Kwota = sumaPrzyjetych, Przyjeta = true });
            }
        }
        public decimal ObliczSumeWplat()
        {
            decimal suma = 0;

            foreach (Operacja operacja in historia)
            {
                if (operacja.Przyjeta == true)
                {
                    suma += operacja.Kwota;
                }
            }
            return suma;
        }
        public decimal ZnajdzNajwiekszaWplate()
        {
            decimal najwieksza = 0;

            foreach (Operacja operacja in historia)
            {
                if (operacja.Przyjeta == true && operacja.Kwota > najwieksza)
                {
                    najwieksza = operacja.Kwota;
                }
            }
            return najwieksza;
        }
        public bool Wyplac(decimal kwota)
        {

            if (kwota <= 0)
            {
                Console.WriteLine("Nie można wypłacić kwoty ujemnej lub równej 0!");
                return false;
            }
            else if (kwota > _saldo)
            {
                Console.WriteLine("Nie wystarcza środków na koncie!");
                return false;
            } else
            {
                _saldo -= kwota;
                Console.WriteLine($"Wypłacono: {kwota} PLN. Aktualne saldo: {_saldo} PLN");
                return true;
            }
        }
        public void WyswietliInformacje()
        {
            Console.WriteLine($"Właścieciel: {_wlasciel}");
            Console.WriteLine($"Stan konta: {_saldo} PLN");
            Console.WriteLine($"Wrzucono monet: {_iloscWrzuconych}");
            Console.WriteLine($"Zwrócono monet: {_iloscZwroconych}");
            for (int i = 0; i < Nominaly.ListaNominalow.Length; i++)
            {
                Console.WriteLine($"Monet o nominale {Nominaly.ListaNominalow[i]} PLN: {iloscMonet[i]}");
            }
        }
        public void WyswietlHistorie()
        {
            if(historia.Count == 0)
            {
                Console.WriteLine("Historia jest pusta!");
                return;
            }
            Console.WriteLine("Historia operacji:");
            foreach(Operacja operacja in historia)
            {
                if(operacja.Przyjeta == true)
                {
                    Console.WriteLine($"{operacja.Kwota} PLN | PRZYJĘTO");
                } else
                {
                    Console.WriteLine($"{operacja.Kwota} PLN | ODRZUCONO");
                }
            }
        }
    }
}
