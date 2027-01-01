using System;
using System.Collections.Generic;
using System.Net.Sockets;
using Zajednicko;

namespace Klijent
{
    internal class MeniKlijenta
    {
        private const int VELICINA_BAFERA = 8192;

        private Socket uticnica;
        private List<int> brojeviZahteva;

        public MeniKlijenta(Socket uticnica)
        {
            this.uticnica = uticnica;
            brojeviZahteva = new List<int>();
        }

        public void Pokreni()
        {
            try
            {
                // Server odmah posle povezivanja salje stanje parkinga
                Poruka stanje = Primi();
                Console.WriteLine(stanje.Tekst);

                string izbor = "";
                while (izbor != "0")
                {
                    Console.WriteLine();
                    Console.WriteLine("1 - Zauzmi mesta");
                    Console.WriteLine("2 - Oslobodi mesta");
                    Console.WriteLine("0 - Izlaz");
                    Console.Write("Izbor: ");
                    izbor = Console.ReadLine();

                    switch (izbor)
                    {
                        case "1":
                            Zauzmi();
                            break;
                        case "2":
                            Oslobodi();
                            break;
                        case "0":
                            break;
                        default:
                            Console.WriteLine("Nepoznata opcija.");
                            break;
                    }
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Veza sa serverom je prekinuta: " + ex.SocketErrorCode);
            }
        }

        private void Zauzmi()
        {
            Zauzece zauzece = UnosZauzeca.Unesi();
            Posalji(new Poruka { Tip = TipPoruke.ZahtevZauzeca, Zauzece = zauzece });

            Poruka odgovor = Primi();
            Console.WriteLine(odgovor.Tekst);

            if (odgovor.Tip == TipPoruke.PotvrdaZauzeca)
            {
                brojeviZahteva.Add(odgovor.Zauzece.BrojZahteva);
            }
        }

        private void Oslobodi()
        {
            if (brojeviZahteva.Count == 0)
            {
                Console.WriteLine("Nemate zauzetih mesta.");
                return;
            }

            Console.WriteLine("Vasi zahtevi: " + string.Join(", ", brojeviZahteva));
            int brojZahteva = UnosZauzeca.UnesiBroj("Broj zahteva: ");
            Posalji(new Poruka { Tip = TipPoruke.Oslobadjanje, Tekst = "Oslobađam: " + brojZahteva });

            Poruka odgovor = Primi();
            Console.WriteLine(odgovor.Tekst);

            if (odgovor.Tip == TipPoruke.Racun)
            {
                // Klijent potvrdjuje racun i tek onda brise broj zahteva
                Posalji(new Poruka { Tip = TipPoruke.PotvrdaRacuna });
                brojeviZahteva.Remove(brojZahteva);
            }
        }

        private void Posalji(Poruka poruka)
        {
            uticnica.Send(Serijalizacija.UBajtove(poruka));
        }

        private Poruka Primi()
        {
            byte[] bafer = new byte[VELICINA_BAFERA];
            int brojBajtova = uticnica.Receive(bafer);
            if (brojBajtova == 0)
            {
                // Server je zatvorio vezu
                throw new SocketException((int)SocketError.ConnectionReset);
            }
            return Serijalizacija.IzBajtova(bafer, brojBajtova);
        }
    }
}