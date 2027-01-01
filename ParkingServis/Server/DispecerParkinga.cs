using System;
using System.Collections.Generic;
using System.Globalization;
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
                case TipPoruke.Oslobadjanje:
                    return Oslobodi(primljena.Tekst, klijent);
                case TipPoruke.PotvrdaRacuna:
                    Console.WriteLine("Klijent " + klijent.Adresa + " je potvrdio racun.");
                    return null;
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

            if (!VremeJeValidno(zauzece.VremeOdlaska))
            {
                return NapraviGresku("Nevalidan zahtev: vreme odlaska mora biti kasnije u toku danasnjeg dana.");
            }

            if (zauzece.BrojMesta <= 0)
            {
                return NapraviGresku("Nevalidan zahtev: broj mesta mora biti veci od 0.");
            }

            int slobodnoMesta = parking.UkupnoMesta - parking.ZauzetoMesta;
            if (slobodnoMesta == 0)
            {
                return NapraviGresku("Parking " + parking.BrojParkinga + " je pun.");
            }

            // Ako nema dovoljno mesta, zauzima se koliko je moguce
            if (zauzece.BrojMesta > slobodnoMesta)
            {
                Console.WriteLine("Trazeno mesta: " + zauzece.BrojMesta + ", slobodno: " + slobodnoMesta);
                zauzece.BrojMesta = slobodnoMesta;
            }

            // Cuvaju se podaci samo za automobile koji su dobili mesto
            if (zauzece.Automobili.Count > zauzece.BrojMesta)
            {
                zauzece.Automobili.RemoveRange(zauzece.BrojMesta, zauzece.Automobili.Count - zauzece.BrojMesta);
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

        private Poruka Oslobodi(string tekst, KlijentInfo klijent)
        {
            // Ocekivani format: "Oslobađam: 12345"
            string pocetak = "Oslobađam:";
            int brojZahteva;
            if (tekst == null || !tekst.StartsWith(pocetak) || !int.TryParse(tekst.Substring(pocetak.Length), out brojZahteva))
            {
                return NapraviGresku("Neispravan format poruke za oslobadjanje.");
            }

            if (!klijent.BrojeviZahteva.Contains(brojZahteva))
            {
                return NapraviGresku("Ne postoji vas zahtev sa brojem " + brojZahteva + ".");
            }

            Zauzece zauzece = zauzeca[brojZahteva];
            Parking parking = PronadjiParking(zauzece.BrojParkinga);

            parking.ZauzetoMesta -= zauzece.BrojMesta;

            Console.WriteLine("Zahtev " + brojZahteva + ": oslobodjeno " + zauzece.BrojMesta + " mesta.");
            IspisiStanje(parking);

            foreach (Automobil automobil in zauzece.Automobili)
            {
                Console.WriteLine("Parking napusta: " + automobil);
            }

            int brojSati = IzracunajSate(zauzece);
            decimal iznos = brojSati * zauzece.BrojMesta * parking.CenaPoSatu;
            parking.Zarada += iznos;
            Console.WriteLine("Racun za zahtev " + brojZahteva + ": " + iznos);

            zauzeca.Remove(brojZahteva);
            klijent.BrojeviZahteva.Remove(brojZahteva);

            return new Poruka
            {
                Tip = TipPoruke.Racun,
                Tekst = "Racun: " + brojSati + " h x " + zauzece.BrojMesta + " mesta x " + parking.CenaPoSatu + " = " + iznos,
                Iznos = iznos
            };
        }

        // Broj zapocetih sati od dolaska do najavljenog odlaska
        private int IzracunajSate(Zauzece zauzece)
        {
            DateTime odlazak = zauzece.VremeDolaska.Date + TimeSpan.Parse(zauzece.VremeOdlaska);
            TimeSpan trajanje = odlazak - zauzece.VremeDolaska;
            return (int)Math.Ceiling(trajanje.TotalHours);
        }

        private bool VremeJeValidno(string vremeOdlaska)
        {
            DateTime vreme;
            if (!DateTime.TryParseExact(vremeOdlaska, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out vreme))
            {
                return false;
            }

            // Vreme koje je danas vec proslo znacilo bi odlazak tek sledeceg dana
            return vreme > DateTime.Now;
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