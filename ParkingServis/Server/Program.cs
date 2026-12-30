using System;
using System.Collections.Generic;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PARKING SERVIS - SERVER ===\n");

            List<Parking> parkinzi = UnosParkinga.Unesi();

            Console.WriteLine("\nStanje parkinga:");
            foreach (Parking parking in parkinzi)
            {
                Console.WriteLine("Parking " + parking.BrojParkinga + ": "
                    + parking.ZauzetoMesta + "/" + parking.UkupnoMesta
                    + " zauzeto, cena po satu: " + parking.CenaPoSatu);
            }

            MrezniServer server = new MrezniServer(parkinzi);
            server.OtvoriUticnice();

            Console.WriteLine("\nCekam prijavu klijenta...");
            server.ObradiPrijavu();

            server.PrihvatiKlijenta();

            Console.WriteLine("\nPritisnite Enter za kraj.");
            Console.ReadLine();
        }
    }
}