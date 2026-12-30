using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Zajednicko
{
    public static class Serijalizacija
    {
        // Objekat -> bajtovi (prije slanja)
        public static byte[] UBajtove(Poruka poruka)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(ms, poruka);
                return ms.ToArray();
            }
        }

        // Bajtovi -> objekat (poslije prijema)
        public static Poruka IzBajtova(byte[] bafer, int brojBajtova)
        {
            using (MemoryStream ms = new MemoryStream(bafer, 0, brojBajtova))
            {
                BinaryFormatter bf = new BinaryFormatter();
                return (Poruka)bf.Deserialize(ms);
            }
        }
    }
}