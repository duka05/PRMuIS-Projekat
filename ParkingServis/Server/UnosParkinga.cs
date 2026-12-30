using System;
using System.Collections.Generic;
using System.Globalization;

namespace Server
{
    internal class UnosParkinga
    {
        // Unosi sve parkinge i vraca ih kao listu
        public static List<Parking> Unesi()
        {
            List<Parking> parkinzi = new List<Parking>();

            int brojParkinga = UcitajBroj("Unesite broj parkinga: ", 1, 100);

            for (int i = 1; i <= brojParkinga; i++)
            {
                Console.WriteLine("\nParking " + i);

                Parking parking = new Parking();
                parking.BrojParkinga = i;
                parking.UkupnoMesta = UcitajBroj("  Ukupan broj mesta: ", 1, 10000);
                parking.ZauzetoMesta = UcitajBroj("  Broj zauzetih mesta: ", 0, parking.UkupnoMesta);
                parking.CenaPoSatu = UcitajCenu("  Cena po satu: ");

                parkinzi.Add(parking);
            }

            return parkinzi;
        }

        // Ponavlja unos dok se ne unese ceo broj izmedju min i max
        private static int UcitajBroj(string tekst, int min, int max)
        {
            int broj;
            Console.Write(tekst);

            while (!int.TryParse(Console.ReadLine(), out broj) || broj < min || broj > max)
            {
                Console.WriteLine("  Greska: unesite ceo broj od " + min + " do " + max + ".");
                Console.Write(tekst);
            }

            return broj;
        }

        // Ponavlja unos dok se ne unese cena veca od nule
        private static decimal UcitajCenu(string tekst)
        {
            decimal cena;
            Console.Write(tekst);

            while (!decimal.TryParse(Console.ReadLine(), NumberStyles.AllowDecimalPoint,
                                     CultureInfo.InvariantCulture, out cena) || cena <= 0)
            {
                Console.WriteLine("  Greska: unesite cenu vecu od nule (npr. 100 ili 99.50).");
                Console.Write(tekst);
            }

            return cena;
        }
    }
}