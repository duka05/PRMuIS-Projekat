using System.Collections.Generic;
using System.Net.Sockets;

namespace Server
{
    internal class KlijentInfo
    {
        public Socket Uticnica { get; set; }
        public string Adresa { get; set; }
        public List<int> BrojeviZahteva { get; set; }

        public KlijentInfo()
        {
            BrojeviZahteva = new List<int>();
        }
    }
}