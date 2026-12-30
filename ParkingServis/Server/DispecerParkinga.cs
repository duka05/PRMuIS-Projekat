using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    internal class DispecerParkinga
    {
        private List<Parking> parkinzi;

        public DispecerParkinga(List<Parking> parkinzi)
        {
            this.parkinzi = parkinzi;
        }

        // Implementira Sara (zadaci 3, 4 i 5)
        public Poruka ObradiPoruku(Poruka primljena, KlijentInfo klijent)
        {
            return new Poruka { Tip = TipPoruke.Greska, Tekst = "Nije jos implementirano." };
        }
    }
}