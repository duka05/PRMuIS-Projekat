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
            server.Pokreni();

            Statistika.Ispisi(parkinzi);
            server.ZatvoriUticnice();

            Console.WriteLine("\nServer je ugasen. Pritisnite Enter za izlaz.");
            Console.ReadLine();
        }
    }
}