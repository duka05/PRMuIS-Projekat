using System;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    internal class DispecerParkinga
    {
        private List<Parking> parkinzi;
        private Dictionary<int, Zauzece> zauzeca;
        private Random random;

        public DispecerParkinga(List<Parking> parkinzi)
        {
            this.parkinzi = parkinzi;
            zauzeca = new Dictionary<int, Zauzece>();
            random = new Random();
        }

        public Poruka ObradiPoruku(Poruka primljena, KlijentInfo klijent)
        {
            switch (primljena.Tip)
            {
                case TipPoruke.ZahtevZauzeca:
                    return Zauzmi(primljena.Zauzece, klijent);
                default:
                    return NapraviGresku("Nepoznat tip poruke.");
            }
        }

        private Poruka Zauzmi(Zauzece zauzece, KlijentInfo klijent)
        {
            Parking parking = PronadjiParking(zauzece.BrojParkinga);
            if (parking == null)
            {
                return NapraviGresku("Nevalidan zahtev: parking ne postoji.");
            }

            parking.ZauzetoMesta += zauzece.BrojMesta;

            zauzece.BrojZahteva = NoviBrojZahteva();
            zauzece.VremeDolaska = DateTime.Now;

            zauzeca.Add(zauzece.BrojZahteva, zauzece);
            klijent.BrojeviZahteva.Add(zauzece.BrojZahteva);

            Console.WriteLine("Zahtev " + zauzece.BrojZahteva + ": zauzeto " + zauzece.BrojMesta + " mesta.");
            IspisiStanje(parking);

            return new Poruka
            {
                Tip = TipPoruke.PotvrdaZauzeca,
                Tekst = "Zauzeto mesta: " + zauzece.BrojMesta + ", broj zahteva: " + zauzece.BrojZahteva,
                Zauzece = zauzece
            };
        }

        private Parking PronadjiParking(int brojParkinga)
        {
            foreach (Parking parking in parkinzi)
            {
                if (parking.BrojParkinga == brojParkinga)
                {
                    return parking;
                }
            }
            return null;
        }

        private int NoviBrojZahteva()
        {
            int broj = random.Next(10000, 100000);
            while (zauzeca.ContainsKey(broj))
            {
                broj = random.Next(10000, 100000);
            }
            return broj;
        }

        private void IspisiStanje(Parking parking)
        {
            Console.WriteLine("Parking " + parking.BrojParkinga + ": zauzeto " + parking.ZauzetoMesta + "/" + parking.UkupnoMesta);
        }

        private Poruka NapraviGresku(string tekst)
        {
            return new Poruka { Tip = TipPoruke.Greska, Tekst = tekst };
        }
    }
}