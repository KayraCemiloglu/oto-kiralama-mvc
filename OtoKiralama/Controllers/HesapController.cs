using System.Linq;
using System.Web.Mvc;
using OtoKiralama.Guvenlik;
using OtoKiralama.Models;

namespace OtoKiralama.Controllers
{
    public class HesapController : Controller
    {
        OtoKiralamaEntities db = new OtoKiralamaEntities();



        [HttpGet]
        public ActionResult AdminGiris()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdminGiris(string kullaniciAdi, string sifre)
        {
            ViewBag.KullaniciAdi = kullaniciAdi;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                ModelState.AddModelError("", "Kullanıcı adı ve şifre boş bırakılamaz.");
                return View();
            }

            var admin = db.Adminler.FirstOrDefault(a => a.KullaniciAdi == kullaniciAdi);

            if (!SifreYardimcisi.Dogrula(sifre, admin?.SifreHash))
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View();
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

            var musteri = db.Musteriler.FirstOrDefault(m => m.Eposta == eposta);

            if (!SifreYardimcisi.Dogrula(sifre, musteri?.SifreHash))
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

            musteri.SifreHash = SifreYardimcisi.Hashle(sifre);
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
    }
}
