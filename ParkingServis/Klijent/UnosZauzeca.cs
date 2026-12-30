using System;
using System.Globalization;
using Zajednicko;

namespace Klijent
{
    internal class UnosZauzeca
    {
        public static Zauzece Unesi()
        {
            Zauzece zauzece = new Zauzece();

            zauzece.BrojParkinga = UnesiBroj("Broj parkinga: ");
            zauzece.BrojMesta = UnesiBroj("Broj mesta: ");
            zauzece.VremeOdlaska = UnesiVreme("Vreme odlaska (HH:mm): ");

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