using System;

namespace Zajednicko
{
    [Serializable]
    public class Poruka
    {
        public TipPoruke Tip { get; set; }
        public string Tekst { get; set; }
        public Zauzece Zauzece { get; set; }
        public decimal Iznos { get; set; }
    }
}