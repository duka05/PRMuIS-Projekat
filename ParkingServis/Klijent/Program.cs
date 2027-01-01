using System;
using System.Net;
using System.Net.Sockets;

namespace Klijent
{
    internal class Program
    {
        private const int UDP_PORT = 50001;

        static void Main(string[] args)
        {
            string ipServera = UnesiAdresu();

            Socket uticnica = PrijavaKlijenta.PoveziSe(ipServera, UDP_PORT);
            if (uticnica == null)
            {
                Console.WriteLine("Povezivanje sa serverom nije uspelo.");
                Console.ReadKey();
                return;
            }

            MeniKlijenta meni = new MeniKlijenta(uticnica);
            meni.Pokreni();

            uticnica.Close();
            Console.WriteLine("Kraj rada. Pritisnite bilo koji taster.");
            Console.ReadKey();
        }

        private static string UnesiAdresu()
        {
            IPAddress adresa;
            Console.Write("IP adresa servera (Enter za ovaj racunar): ");
            string unos = Console.ReadLine();
            while (unos != "" && !IPAddress.TryParse(unos, out adresa))
            {
                Console.WriteLine("Neispravna IP adresa.");
                Console.Write("IP adresa servera (Enter za ovaj racunar): ");
                unos = Console.ReadLine();
            }

            if (unos == "")
            {
                return "127.0.0.1";
            }
            return unos;
        }
    }
}