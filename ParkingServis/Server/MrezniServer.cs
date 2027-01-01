using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Server
{
    internal class MrezniServer
    {
        private const int UdpPort = 50001;
        private const int TcpPort = 51000;

        private const int VremeProvere = 10000; // mikrosekunde (10 ms)

        private List<Parking> parkinzi;
        private List<KlijentInfo> klijenti;
        private DispecerParkinga dispecer;
        private IPAddress adresaServera;
        private Socket udpUticnica;
        private Socket tcpUticnica;

        public MrezniServer(List<Parking> parkinzi)
        {
            this.parkinzi = parkinzi;
            klijenti = new List<KlijentInfo>();
            dispecer = new DispecerParkinga(parkinzi);
            adresaServera = PronadjiAdresu();
        }

        // Pravi UDP uticnicu za prijavu i TCP uticnicu za rad sa klijentima
        public void OtvoriUticnice()
        {
            udpUticnica = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udpUticnica.Bind(new IPEndPoint(IPAddress.Any, UdpPort));

            tcpUticnica = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            tcpUticnica.Bind(new IPEndPoint(IPAddress.Any, TcpPort));
            tcpUticnica.Listen(10);

            udpUticnica.Blocking = false;
            tcpUticnica.Blocking = false;

            Console.WriteLine("\nUDP uticnica za prijavu: " + adresaServera + ":" + UdpPort);
            Console.WriteLine("TCP uticnica: " + adresaServera + ":" + TcpPort);
        }

        // Polling petlja: redom proverava da li na nekoj uticnici ima nesto novo
        public void Pokreni()
        {
            Console.WriteLine("\nServer radi. Cekam klijente... (Q za kraj rada)");
            bool radi = true;

            while (radi)
            {
                if (udpUticnica.Poll(VremeProvere, SelectMode.SelectRead))
                {
                    ObradiPrijavu();
                }

                if (tcpUticnica.Poll(VremeProvere, SelectMode.SelectRead))
                {
                    PrihvatiKlijenta();
                }

                // Ide se unazad jer se klijent moze ukloniti iz liste
                for (int i = klijenti.Count - 1; i >= 0; i--)
                {
                    if (klijenti[i].Uticnica.Poll(VremeProvere, SelectMode.SelectRead))
                    {
                        ObradiKlijenta(klijenti[i]);
                    }
                }

                // Taster Q zavrsava rad servera
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
                {
                    radi = false;
                }
            }
        }

        // Zatvara uticnice svih klijenata i obe uticnice servera
        public void ZatvoriUticnice()
        {
            foreach (KlijentInfo klijent in klijenti)
            {
                klijent.Uticnica.Close();
            }

            klijenti.Clear();
            tcpUticnica.Close();
            udpUticnica.Close();
        }

        // Prima poruku PRIJAVA i vraca klijentu IP adresu i port TCP uticnice
        private void ObradiPrijavu()
        {
            try
            {
                byte[] bafer = new byte[1024];
                EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);

                int brojBajtova = udpUticnica.ReceiveFrom(bafer, ref posiljalac);
                string poruka = Encoding.UTF8.GetString(bafer, 0, brojBajtova);

                if (poruka == "PRIJAVA")
                {
                    string odgovor = adresaServera + ":" + TcpPort;
                    udpUticnica.SendTo(Encoding.UTF8.GetBytes(odgovor), posiljalac);
                    Console.WriteLine("Prijavio se klijent: " + posiljalac);
                }
            }
            catch (SocketException)
            {
                Console.WriteLine("Greska pri prijavi klijenta.");
            }
        }

        // Prihvata TCP konekciju, pamti klijenta i salje mu stanje parkinga
        private void PrihvatiKlijenta()
        {
            Socket uticnica = tcpUticnica.Accept();
            uticnica.Blocking = false;

            KlijentInfo klijent = new KlijentInfo();
            klijent.Uticnica = uticnica;
            klijent.Adresa = uticnica.RemoteEndPoint.ToString();
            klijenti.Add(klijent);

            Poruka stanje = new Poruka();
            stanje.Tip = TipPoruke.Stanje;
            stanje.Tekst = NapraviStanje();
            uticnica.Send(Serijalizacija.UBajtove(stanje));

            Console.WriteLine("Povezan klijent: " + klijent.Adresa);
        }

        // Cita zahtev klijenta i salje mu odgovor dispecera
        private void ObradiKlijenta(KlijentInfo klijent)
        {
            try
            {
                byte[] bafer = new byte[8192];
                int brojBajtova = klijent.Uticnica.Receive(bafer);

                if (brojBajtova == 0)
                {
                    UkloniKlijenta(klijent);
                    return;
                }

                Poruka primljena = Serijalizacija.IzBajtova(bafer, brojBajtova);
                Poruka odgovor = dispecer.ObradiPoruku(primljena, klijent);

                if (odgovor != null)
                {
                    klijent.Uticnica.Send(Serijalizacija.UBajtove(odgovor));
                }
            }
            catch (SocketException)
            {
                UkloniKlijenta(klijent);
            }
        }

        

        // Zatvara uticnicu i brise klijenta, a server nastavlja da radi
        private void UkloniKlijenta(KlijentInfo klijent)
        {
            klijent.Uticnica.Close();
            klijenti.Remove(klijent);
            Console.WriteLine("Klijent je prekinuo vezu: " + klijent.Adresa);
        }

        // Pravi tekst sa brojem parkinga i zauzetoscu svakog od njih
        private string NapraviStanje()
        {
            string tekst = "Broj parkinga: " + parkinzi.Count;

            foreach (Parking parking in parkinzi)
            {
                tekst += "\nParking " + parking.BrojParkinga + ": "
                    + parking.ZauzetoMesta + "/" + parking.UkupnoMesta + " zauzeto";
            }

            return tekst;
        }

        // Trazi IPv4 adresu ovog racunara
        private IPAddress PronadjiAdresu()
        {
            foreach (IPAddress adresa in Dns.GetHostAddresses(Dns.GetHostName()))
            {
                if (adresa.AddressFamily == AddressFamily.InterNetwork)
                {
                    return adresa;
                }
            }

            return IPAddress.Loopback;
        }
    }
}