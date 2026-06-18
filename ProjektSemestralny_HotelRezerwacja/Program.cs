using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Schema;

namespace ProjektSemestralny_HotelRezerwacja
{
    internal class Program
    {
        class Pokoj
        {
            public int Numer;
            public decimal CenaZaDobe = 350;
            public bool CzyZarezerwowany = false;
        }

        class Rezerwacja
        {
            public Pokoj NumerRezerwacji;
            public int IloscDni;

            public Rezerwacja(Pokoj Pokoj, int IloscDni, bool CzyZarezerwowany)
            {
                NumerRezerwacji = Pokoj;
                this.IloscDni = IloscDni;
                NumerRezerwacji.CzyZarezerwowany = CzyZarezerwowany;
            }
        }

        class Hotel
        {
            public List<Pokoj> Pokoje = new List<Pokoj>();

            public Hotel()
            {
                for (int i = 1; i <= 20; i++)
                {
                    Pokoje.Add(new Pokoj { Numer = i });
                }
            }

            public void WolnePokoje()
            {
                Console.WriteLine("\n<WOLNE POKOJE>\n");

                foreach (var i in Pokoje)
                {
                    if (i.CzyZarezerwowany == false)
                    {
                        Console.WriteLine($"Pokoj numer: {i.Numer}");
                    }
                    else
                    {
                        Console.WriteLine($"Pokoj numer {i.Numer} jest zarezerwowany.");
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            Hotel MojHotel = new Hotel();

            while (true)
            {
                int menuglowne = MenuGlowne();

                if (menuglowne == 1)
                {
                    Console.Clear();
                    MojHotel.WolnePokoje();

                    while (true)
                    {
                        int menurezerwacji = MenuRezerwacji();

                        if (menurezerwacji == 1)
                        {
                            int wyborpokoju = WyborPokoju();

                            Pokoj ZnalezionyPokoj = null;

                            foreach (var p in MojHotel.Pokoje)
                            {
                                if (p.Numer == wyborpokoju && p.CzyZarezerwowany == false)
                                {
                                    ZnalezionyPokoj = p;
                                    break;
                                }
                            }
                            if (ZnalezionyPokoj != null)
                            {
                                while (true)
                                {
                                    Console.Clear();

                                    bool UdanaRezerwacja = false;

                                    int menuiloscdni = MenuIloscDni();

                                    if (menuiloscdni == 1)
                                    {
                                        int wyboriloscidni = WyborIloscDni();

                                        if (wyboriloscidni > 0 && wyboriloscidni < 31)
                                        {
                                            Console.Clear();
                                            int menumetodaplatnosci = MenuMetodaPlatnosci();

                                            switch (menumetodaplatnosci)
                                            {
                                                case 1:
                                                    Console.Clear();
                                                    UdanaRezerwacjaWiadomosc(
                                                        "Gotowka",
                                                        ObliczanieKosztu(
                                                            ZnalezionyPokoj,
                                                            wyboriloscidni
                                                        ),
                                                        ZnalezionyPokoj.Numer,
                                                        wyboriloscidni
                                                    );
                                                    UdanaRezerwacja = true;
                                                    break;
                                                case 2:
                                                    Console.Clear();
                                                    UdanaRezerwacjaWiadomosc(
                                                        "Karta",
                                                        ObliczanieKosztu(
                                                            ZnalezionyPokoj,
                                                            wyboriloscidni
                                                        ),
                                                        ZnalezionyPokoj.Numer,
                                                        wyboriloscidni
                                                    );
                                                    UdanaRezerwacja = true;
                                                    break;
                                                case 3:
                                                    continue;
                                                default:
                                                    Console.WriteLine("Podaj poprawna opcje!");
                                                    continue;
                                            }
                                            if (UdanaRezerwacja)
                                            {
                                                Rezerwacja Rezerwacja = new Rezerwacja(
                                                    ZnalezionyPokoj,
                                                    wyboriloscidni,
                                                    true
                                                );
                                            }
                                            Console.WriteLine("...");
                                            Console.ReadKey();
                                            Console.Clear();
                                            break;
                                        }
                                    }
                                    else if (menuiloscdni == 2)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Wybierz poprawna opcje!");
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine(
                                    "\nBrak wolnych pokoi lub pokoj o takim numerze nie istnieje!"
                                );
                            }
                        }
                        else if (menurezerwacji == 2)
                        {
                            break;
                        }
                        break;
                    }
                }
                else if (menuglowne == 2)
                {
                    Console.WriteLine("Zegnam.");
                    break;
                }
                else
                {
                    Console.WriteLine("Wybierz poprawna opcje!");
                }
            }
        }

        static int MenuGlowne()
        {
            Console.WriteLine("\n<MENU GLOWNE>");
            Console.WriteLine("\n1 - Dokonaj rezerwacji\n2 - Wyjdz");
            Console.Write("\nWybierz opcje: ");

            int.TryParse(Console.ReadLine(), out int WyborMenu);
            return WyborMenu;
        }

        static int MenuRezerwacji()
        {
            Console.WriteLine("\n<MENU REZERWACJI>");
            Console.WriteLine("\n1 - Wybierz numer pokoju\n2 - Cofnij");
            Console.Write("\nWybierz opcje: ");

            int.TryParse(Console.ReadLine(), out int WyborRezerwacja);
            return WyborRezerwacja;
        }

        static int WyborPokoju()
        {
            Console.WriteLine("\n<WYBOR POKOJU>");
            Console.Write("\nPodaj numer: ");
            int.TryParse(Console.ReadLine(), out int WyborPokoju);
            return WyborPokoju;
        }

        static int MenuIloscDni()
        {
            Console.WriteLine("\n<MENU DNI>");
            Console.WriteLine("\n*Cena za dobe to 350zl*");
            Console.WriteLine("\n1 - Podaj ilosc dni\n2 - Cofnij");
            Console.Write("\nWybierz opcje: ");

            int.TryParse(Console.ReadLine(), out int WyborDni);
            return WyborDni;
        }

        static int WyborIloscDni()
        {
            Console.WriteLine("\n<WYBOR DNI>");
            Console.Write("\nPodaj ilosc dni: ");
            int.TryParse(Console.ReadLine(), out int WyborIlosciDni);
            return WyborIlosciDni;
        }

        static int MenuMetodaPlatnosci()
        {
            Console.WriteLine("\n<METODA PLATNOSCI>");
            Console.Write("\n1 - Gotowka (Na miejscu)\n2 - Karta (Online)\n3 - Cofnij");
            Console.Write("\n\nPodaj opcje: ");
            int.TryParse(Console.ReadLine(), out int MenuMetodaPlatnosci);
            return MenuMetodaPlatnosci;
        }

        static decimal ObliczanieKosztu(Pokoj pokoj, int iloscDni)
        {
            return pokoj.CenaZaDobe * iloscDni;
        }

        static void UdanaRezerwacjaWiadomosc(
            string MetodaPlatnosci,
            decimal Naleznosc,
            int NumerPokoju,
            int IloscDni
        )
        {
            Console.WriteLine(
                $"Gratulacje!\n\nZarezerwowano pokoj numer: {NumerPokoju}\n Ilosc dni: {IloscDni}\n Laczny koszt: {Naleznosc} zl\n Metoda platnosci: {MetodaPlatnosci}"
            );
        }
    }
}
