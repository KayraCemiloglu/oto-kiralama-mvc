using System;
using System.Security.Cryptography;

namespace OtoKiralama.Guvenlik
{
    // Şifreleri PBKDF2 ile saklar. Kayıt biçimi: pbkdf2-sha256$tekrar$tuz$ozet
    public static class SifreYardimcisi
    {
        private const string Etiket = "pbkdf2-sha256";
        private const int TekrarSayisi = 600000;
        private const int TuzBoyutu = 16;
        private const int OzetBoyutu = 32;

        // Kullanıcı bulunamadığında da aynı sürede cevap verebilmek için kullanılır.
        private static readonly string BosHash = Hashle(Guid.NewGuid().ToString());

        public static string Hashle(string sifre)
        {
            byte[] tuz = new byte[TuzBoyutu];
            using (RandomNumberGenerator rastgele = RandomNumberGenerator.Create())
                rastgele.GetBytes(tuz);

            byte[] ozet = OzetHesapla(sifre, tuz, TekrarSayisi, OzetBoyutu);
            return Etiket + "$" + TekrarSayisi + "$" + Convert.ToBase64String(tuz) + "$" + Convert.ToBase64String(ozet);
        }

        // Kullanıcı yoksa kayitliHash null gönderilir, sonuç her zaman false olur.
        public static bool Dogrula(string sifre, string kayitliHash)
        {
            bool kullaniciVar = kayitliHash != null;
            string[] parcalar = (kayitliHash ?? BosHash).Split('$');

            int tekrar;
            if (parcalar.Length != 4 || parcalar[0] != Etiket || !int.TryParse(parcalar[1], out tekrar) || tekrar < 1)
                return false;

            byte[] tuz, beklenen;
            try
            {
                tuz = Convert.FromBase64String(parcalar[2]);
                beklenen = Convert.FromBase64String(parcalar[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (tuz.Length < 8 || beklenen.Length != OzetBoyutu)
                return false;

            byte[] hesaplanan = OzetHesapla(sifre, tuz, tekrar, OzetBoyutu);
            return SabitSuredeEsit(hesaplanan, beklenen) && kullaniciVar;
        }

        private static byte[] OzetHesapla(string sifre, byte[] tuz, int tekrar, int boyut)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(sifre, tuz, tekrar, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(boyut);
        }

        // İlk farkta durmaz, böylece karşılaştırma süresi ipucu vermez.
        private static bool SabitSuredeEsit(byte[] a, byte[] b)
        {
            int fark = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                fark |= a[i] ^ b[i];
            return fark == 0;
        }
    }
}
