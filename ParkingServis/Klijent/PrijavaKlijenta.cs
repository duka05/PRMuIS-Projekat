using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Klijent
{
    internal class PrijavaKlijenta
    {
        // Prijavljuje klijenta preko UDP-a i vraca povezanu TCP uticnicu.
        // Ako povezivanje ne uspe, vraca null.
        public static Socket PoveziSe(string ipServera, int udpPort)
        {
            Socket udpUticnica = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udpUticnica.ReceiveTimeout = 5000;

            try
            {
                // 1. Slanje prijave preko UDP-a
                EndPoint server = new IPEndPoint(IPAddress.Parse(ipServera), udpPort);
                udpUticnica.SendTo(Encoding.UTF8.GetBytes("PRIJAVA"), server);

                // 2. Prijem odgovora u obliku "IP:port"
                byte[] bafer = new byte[1024];
                int brojBajtova = udpUticnica.ReceiveFrom(bafer, ref server);
                string odgovor = Encoding.UTF8.GetString(bafer, 0, brojBajtova);
                string[] delovi = odgovor.Split(':');

                // 3. Povezivanje na TCP uticnicu servera
                Socket tcpUticnica = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                tcpUticnica.Connect(new IPEndPoint(IPAddress.Parse(delovi[0]), int.Parse(delovi[1])));

                return tcpUticnica;
            }
            catch (SocketException)
            {
                Console.WriteLine("Greska: server nije dostupan.");
                return null;
            }
            finally
            {
                udpUticnica.Close();
            }
        }
    }
}