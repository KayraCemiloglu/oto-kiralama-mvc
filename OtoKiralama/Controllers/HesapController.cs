using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using OtoKiralama.Models;

namespace OtoKiralama.Controllers
{
    public class HesapController : Controller
    {
        OtoKiralamaEntities db = new OtoKiralamaEntities();



        [HttpGet]
        public ActionResult AdminGiris()
        {
            return View(new Admin());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdminGiris(Admin model)
        {
            if (string.IsNullOrWhiteSpace(model.KullaniciAdi) || string.IsNullOrWhiteSpace(model.Sifre))
            {
                ModelState.AddModelError("", "Kullanıcı adı ve şifre boş bırakılamaz.");
                return View(model);
            }


            var admin = db.Adminler
                .Where(a => a.KullaniciAdi == model.KullaniciAdi && a.Sifre == model.Sifre)
                .FirstOrDefault();

            if (admin == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            Session.Clear();
            Session["AdminID"] = admin.AdminID;
            Session["AdminAdi"] = admin.KullaniciAdi;
            return RedirectToAction("Rapor", "Kiralamalar");
        }



        [HttpGet]
        public ActionResult Giris()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Giris(string eposta, string sifre)
        {
            ViewBag.Eposta = eposta;

            if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(sifre))
            {
                ModelState.AddModelError("", "E-posta ve şifre boş bırakılamaz.");
                return View();
            }

            string hash = SifreyiHashle(sifre);
            var musteri = db.Musteriler
                .Where(m => m.Eposta == eposta && m.SifreHash == hash)
                .FirstOrDefault();

            if (musteri == null)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View();
            }

            Session.Clear();
            Session["MusteriID"] = musteri.MusteriID;
            Session["AdSoyad"] = musteri.AdSoyad;
            return RedirectToAction("Index", "Home");
        }



        [HttpGet]
        public ActionResult Kayit()
        {
            return View(new Musteri());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Kayit(Musteri musteri, string sifre, string sifreTekrar)
        {
            if (string.IsNullOrWhiteSpace(musteri.AdSoyad))
                ModelState.AddModelError("AdSoyad", "Ad soyad boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(musteri.Telefon) || musteri.Telefon.Length < 10)
                ModelState.AddModelError("Telefon", "Telefon en az 10 haneli olmalı.");

            if (string.IsNullOrWhiteSpace(musteri.Eposta) || !musteri.Eposta.Contains("@"))
                ModelState.AddModelError("Eposta", "Geçerli bir e-posta giriniz.");
            else if (db.Musteriler.Any(m => m.Eposta == musteri.Eposta))
                ModelState.AddModelError("Eposta", "Bu e-posta ile kayıtlı bir hesap var.");

            if (string.IsNullOrEmpty(sifre) || sifre.Length < 5)
                ModelState.AddModelError("sifre", "Şifre en az 5 karakter olmalı.");
            else if (sifre != sifreTekrar)
                ModelState.AddModelError("sifreTekrar", "Şifreler aynı değil.");

            if (!ModelState.IsValid)
                return View(musteri);

            musteri.SifreHash = SifreyiHashle(sifre);
            db.Musteriler.Add(musteri);
            db.SaveChanges();

            TempData["Mesaj"] = "Kayıt başarılı. Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Giris");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cikis()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }


        private string SifreyiHashle(string sifre)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] baytlar = sha.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                StringBuilder sonuc = new StringBuilder();
                foreach (byte b in baytlar)
                    sonuc.Append(b.ToString("x2"));
                return sonuc.ToString();
            }
        }
    }
}
