using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    internal class MrezniServer
    {
        private const int UdpPort = 50001;
        private const int TcpPort = 51000;

        private List<Parking> parkinzi;
        private IPAddress adresaServera;
        private Socket udpUticnica;
        private Socket tcpUticnica;

        public MrezniServer(List<Parking> parkinzi)
        {
            this.parkinzi = parkinzi;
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