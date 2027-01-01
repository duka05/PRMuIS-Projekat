using System;
using System.Globalization;
using Zajednicko;

namespace Klijent
{
    internal class UnosZauzeca
    {
        // Ogranicenja da poruka sigurno stane u bafer od 8192 bajta
        private const int MAX_AUTOMOBILA = 20;
        private const int MAX_DUZINA = 30;

        public static Zauzece Unesi()
        {
            Zauzece zauzece = new Zauzece();

            zauzece.BrojParkinga = UnesiBroj("Broj parkinga: ");
            zauzece.BrojMesta = UnesiBroj("Broj mesta: ");
            zauzece.VremeOdlaska = UnesiVreme("Vreme odlaska (HH:mm): ");

            Console.Write("Da li zelite da unesete podatke o automobilima? (da/ne): ");
            if (Console.ReadLine() == "da")
            {
                UnesiAutomobile(zauzece);
            }

            return zauzece;
        }

        public static int UnesiBroj(string poruka)
        {
            int broj;
            Console.Write(poruka);
            while (!int.TryParse(Console.ReadLine(), out broj) || broj <= 0)
            {
                Console.WriteLine("Unesite ceo broj veci od 0.");
                Console.Write(poruka);
            }
            return broj;
        }

        private static void UnesiAutomobile(Zauzece zauzece)
        {
            int brojAutomobila = zauzece.BrojMesta;
            if (brojAutomobila > MAX_AUTOMOBILA)
            {
                brojAutomobila = MAX_AUTOMOBILA;
                Console.WriteLine("Podaci se unose za najvise " + MAX_AUTOMOBILA + " automobila.");
            }

            for (int i = 1; i <= brojAutomobila; i++)
            {
                Console.WriteLine("Automobil " + i + ":");

                Automobil automobil = new Automobil();
                automobil.Proizvodjac = UnesiTekst("  Proizvodjac: ");
                automobil.Model = UnesiTekst("  Model: ");
                automobil.Boja = UnesiTekst("  Boja: ");
                automobil.Registracija = UnesiTekst("  Registarski broj: ");

                zauzece.Automobili.Add(automobil);
            }
        }

        private static string UnesiTekst(string poruka)
        {
            Console.Write(poruka);
            string unos = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(unos) || unos.Length > MAX_DUZINA)
            {
                Console.WriteLine("  Unesite tekst do " + MAX_DUZINA + " znakova.");
                Console.Write(poruka);
                unos = Console.ReadLine();
            }
            return unos;
        }

        private static string UnesiVreme(string poruka)
        {
            DateTime vreme;
            Console.Write(poruka);
            string unos = Console.ReadLine();
            while (!DateTime.TryParseExact(unos, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out vreme))
            {
                Console.WriteLine("Vreme mora biti u formatu HH:mm, na primer 18:30.");
                Console.Write(poruka);
                unos = Console.ReadLine();
            }
            return unos;
        }
    }
}