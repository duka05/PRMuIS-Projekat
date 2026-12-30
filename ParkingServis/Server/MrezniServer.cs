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

        private List<Parking> parkinzi;
        private List<KlijentInfo> klijenti;
        private IPAddress adresaServera;
        private Socket udpUticnica;
        private Socket tcpUticnica;

        public MrezniServer(List<Parking> parkinzi)
        {
            this.parkinzi = parkinzi;
            klijenti = new List<KlijentInfo>();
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

            Console.WriteLine("\nUDP uticnica za prijavu: " + adresaServera + ":" + UdpPort);
            Console.WriteLine("TCP uticnica: " + adresaServera + ":" + TcpPort);
        }

        // Prima poruku PRIJAVA i vraca klijentu IP adresu i port TCP uticnice
        public void ObradiPrijavu()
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

        // Prihvata TCP konekciju, pamti klijenta i salje mu stanje parkinga
        public void PrihvatiKlijenta()
        {
            Socket uticnica = tcpUticnica.Accept();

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