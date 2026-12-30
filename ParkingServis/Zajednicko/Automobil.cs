using System;

namespace Zajednicko
{
    [Serializable]
    public class Automobil
    {
        public string Proizvodjac { get; set; }
        public string Model { get; set; }
        public string Boja { get; set; }
        public string Registracija { get; set; }

        public override string ToString()
        {
            return Proizvodjac + " " + Model + ", boja: " + Boja + ", tablice: " + Registracija;
        }
    }
}