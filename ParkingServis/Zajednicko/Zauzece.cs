using System;
using System.Collections.Generic;

namespace Zajednicko
{
    [Serializable]
    public class Zauzece
    {
        // Popunjava klijent
        public int BrojParkinga { get; set; }
        public int BrojMesta { get; set; }
        public string VremeOdlaska { get; set; }
        public List<Automobil> Automobili { get; set; }

        // Popunjava server
        public int BrojZahteva { get; set; }
        public DateTime VremeDolaska { get; set; }

        public Zauzece()
        {
            Automobili = new List<Automobil>();
        }
    }
}