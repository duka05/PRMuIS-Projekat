using System;
using System.Net.Sockets;

namespace Klijent
{
    internal class Program
    {
        private const int UDP_PORT = 50001;

        static void Main(string[] args)
        {
            Console.Write("IP adresa servera (Enter za ovaj racunar): ");
            string ipServera = Console.ReadLine();
            if (ipServera == "")
            {
                ipServera = "127.0.0.1";
            }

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
    }
}