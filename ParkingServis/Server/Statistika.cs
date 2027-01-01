using System;
using System.Collections.Generic;

namespace Server
{
    internal class Statistika
    {
        // Ispisuje ukupnu zaradu za svaki parking
        public static void Ispisi(List<Parking> parkinzi)
        {
            Console.WriteLine("\n=== STATISTIKA ===");

            foreach (Parking parking in parkinzi)
            {
                Console.WriteLine("Parking " + parking.BrojParkinga
                    + ": ukupna zarada " + parking.Zarada);
            }
        }
    }
}