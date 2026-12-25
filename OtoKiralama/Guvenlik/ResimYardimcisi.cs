using System;
using System.IO;
using System.Web;

namespace OtoKiralama.Guvenlik
{
    // Yüklenen dosyanın gerçekten izin verilen bir resim olduğunu kontrol eder.
    public static class ResimYardimcisi
    {
        public const int EnFazlaBoyut = 3 * 1024 * 1024;

        // Sorun yoksa null, varsa kullanıcıya gösterilecek mesajı döndürür.
        public static string Kontrol(HttpPostedFileBase resim)
        {
            if (resim.ContentLength > EnFazlaBoyut)
                return "Fotoğraf en fazla 3 MB olabilir.";

            string gercekUzanti = UzantiBul(resim.InputStream);
            string gelenUzanti = (Path.GetExtension(resim.FileName) ?? "").ToLowerInvariant();
            if (gelenUzanti == ".jpeg")
                gelenUzanti = ".jpg";

            if (gercekUzanti == null || gercekUzanti != gelenUzanti)
                return "Sadece JPG, PNG veya WEBP fotoğraf yükleyebilirsiniz.";

            return null;
        }

        // Kullanıcının verdiği ad kullanılmaz: rastgele ad ve içerikten bulunan uzantı.
        public static string YeniDosyaAdi(HttpPostedFileBase resim)
        {
            string uzanti = UzantiBul(resim.InputStream);
            if (uzanti == null)
                throw new InvalidOperationException("Geçersiz resim dosyası.");
            return Guid.NewGuid().ToString("N") + uzanti;
        }

        // Dosya türünü adından değil, ilk baytlarından anlar.
        private static string UzantiBul(Stream akis)
        {
            byte[] bas = new byte[12];
            akis.Position = 0;
            int toplam = 0, okunan;
            while (toplam < bas.Length && (okunan = akis.Read(bas, toplam, bas.Length - toplam)) > 0)
                toplam += okunan;
            akis.Position = 0;

            if (toplam < bas.Length)
                return null;
            if (Eslesir(bas, 0, 0xFF, 0xD8, 0xFF))
                return ".jpg";
            if (Eslesir(bas, 0, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A))
                return ".png";
            if (Eslesir(bas, 0, 0x52, 0x49, 0x46, 0x46) && Eslesir(bas, 8, 0x57, 0x45, 0x42, 0x50))
                return ".webp";
            return null;
        }

        private static bool Eslesir(byte[] veri, int baslangic, params byte[] imza)
        {
            for (int i = 0; i < imza.Length; i++)
                if (veri[baslangic + i] != imza[i])
                    return false;
            return true;
        }
    }
}
