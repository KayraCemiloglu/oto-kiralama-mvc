using System.Linq;
using System.Web.Mvc;
using OtoKiralama.Models;

namespace OtoKiralama.Controllers
{

    public class MusterilerController : Controller
    {
        OtoKiralamaEntities db = new OtoKiralamaEntities();

        [HttpGet]
        public ActionResult Index(string arama)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var musteriler = db.Musteriler.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
                musteriler = musteriler.Where(m => m.AdSoyad.Contains(arama) || m.Eposta.Contains(arama));

            ViewBag.Arama = arama;
            return View(musteriler.OrderBy(m => m.AdSoyad).ToList());
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var musteri = db.Musteriler.Find(id);
            if (musteri == null) return HttpNotFound();

            return View(musteri);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Musteri input)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var musteri = db.Musteriler.Find(input.MusteriID);
            if (musteri == null) return HttpNotFound();

            if (string.IsNullOrWhiteSpace(input.AdSoyad))
                ModelState.AddModelError("AdSoyad", "Ad soyad boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(input.Telefon) || input.Telefon.Length < 10)
                ModelState.AddModelError("Telefon", "Telefon en az 10 haneli olmalı.");

            if (string.IsNullOrWhiteSpace(input.Eposta) || !input.Eposta.Contains("@"))
                ModelState.AddModelError("Eposta", "Geçerli bir e-posta giriniz.");
            else if (db.Musteriler.Any(m => m.Eposta == input.Eposta && m.MusteriID != input.MusteriID))
                ModelState.AddModelError("Eposta", "Bu e-posta başka bir hesapta kayıtlı.");

            if (!ModelState.IsValid)
                return View(input);

            musteri.AdSoyad = input.AdSoyad;
            musteri.Telefon = input.Telefon;
            musteri.Eposta = input.Eposta;
            db.SaveChanges();

            TempData["Mesaj"] = "Müşteri bilgileri güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var musteri = db.Musteriler.Find(id);
            if (musteri == null) return HttpNotFound();

            return View(musteri);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var musteri = db.Musteriler.Find(id);
            if (musteri == null) return HttpNotFound();

            if (db.Kiralamalar.Any(k => k.MusteriID == id))
            {
                TempData["Hata"] = "Bu müşterinin kiralama kayıtları var. Önce kiralamaları silmelisiniz.";
                return RedirectToAction("Index");
            }

            db.Musteriler.Remove(musteri);
            db.SaveChanges();
            TempData["Mesaj"] = "Müşteri silindi.";
            return RedirectToAction("Index");
        }
    }
}
