using System;
using System.Linq;
using System.Web.Mvc;
using OtoKiralama.Models;

namespace OtoKiralama.Controllers
{

    public class KiralamalarController : Controller
    {
        OtoKiralamaEntities db = new OtoKiralamaEntities();


        [HttpGet]
        public ActionResult Rapor()
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            ViewBag.AracSayisi = db.Araclar.Count();
            ViewBag.MusaitSayisi = db.Araclar.Count(a => a.Musait == true);
            ViewBag.MusteriSayisi = db.Musteriler.Count();
            ViewBag.BekleyenSayisi = db.Kiralamalar.Count(k => k.Durum == "Beklemede");


            ViewBag.ToplamGelir = db.Kiralamalar
                .Where(k => k.Durum == "Kirada" || k.Durum == "Teslim Edildi")
                .Sum(k => (int?)k.ToplamUcret) ?? 0;

            var kiradakiler = db.Kiralamalar
                .Include("Arac")
                .Include("Musteri")
                .Where(k => k.Durum == "Kirada")
                .OrderBy(k => k.TeslimTarihi)
                .ToList();

            return View(kiradakiler);
        }

        [HttpGet]
        public ActionResult Index(string durum)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");


            var kiralamalar = db.Kiralamalar.Include("Arac").Include("Musteri").AsQueryable();

            if (!string.IsNullOrEmpty(durum))
                kiralamalar = kiralamalar.Where(k => k.Durum == durum);

            ViewBag.Durum = durum;
            return View(kiralamalar.OrderByDescending(k => k.KiralamaID).ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            ListeleriHazirla();
            return View(new Kiralama { AlisTarihi = DateTime.Today, TeslimTarihi = DateTime.Today.AddDays(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Kiralama input)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var arac = db.Araclar.Find(input.AracID);
            var musteri = db.Musteriler.Find(input.MusteriID);

            if (musteri == null)
                ModelState.AddModelError("MusteriID", "Müşteri seçiniz.");

            if (arac == null)
                ModelState.AddModelError("AracID", "Araç seçiniz.");
            else if (arac.Musait == false)
                ModelState.AddModelError("AracID", "Bu araç şu an müsait değil.");

            if (input.TeslimTarihi <= input.AlisTarihi)
                ModelState.AddModelError("TeslimTarihi", "Teslim tarihi alış tarihinden sonra olmalı.");

            if (!ModelState.IsValid)
            {
                ListeleriHazirla();
                return View(input);
            }


            int gun = (input.TeslimTarihi - input.AlisTarihi).Days;
            input.ToplamUcret = gun * arac.GunlukUcret;
            input.Durum = "Kirada";
            arac.Musait = false;

            db.Kiralamalar.Add(input);
            db.SaveChanges();
            TempData["Mesaj"] = "Kiralama eklendi. Toplam ücret: " + input.ToplamUcret + " TL";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var kiralama = db.Kiralamalar.Find(id);
            if (kiralama == null) return HttpNotFound();

            ViewBag.Durumlar = new SelectList(new[] { "Beklemede", "Kirada", "Teslim Edildi", "İptal" }, kiralama.Durum);
            return View(kiralama);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Kiralama input)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var kiralama = db.Kiralamalar.Find(input.KiralamaID);
            if (kiralama == null) return HttpNotFound();

            var arac = db.Araclar.Find(kiralama.AracID);
            string eskiDurum = kiralama.Durum;

            if (input.TeslimTarihi <= input.AlisTarihi)
                ModelState.AddModelError("TeslimTarihi", "Teslim tarihi alış tarihinden sonra olmalı.");


            if (input.Durum == "Kirada" && eskiDurum != "Kirada" && arac.Musait == false)
                ModelState.AddModelError("Durum", "Bu araç şu an başka bir müşteride, onaylanamaz.");

            if (!ModelState.IsValid)
            {
                input.Arac = arac;
                input.Musteri = db.Musteriler.Find(kiralama.MusteriID);
                ViewBag.Durumlar = new SelectList(new[] { "Beklemede", "Kirada", "Teslim Edildi", "İptal" }, input.Durum);
                return View(input);
            }

            kiralama.AlisTarihi = input.AlisTarihi;
            kiralama.TeslimTarihi = input.TeslimTarihi;
            kiralama.Durum = input.Durum;
            kiralama.ToplamUcret = (input.TeslimTarihi - input.AlisTarihi).Days * arac.GunlukUcret;


            if (input.Durum == "Kirada")
                arac.Musait = false;
            else if (eskiDurum == "Kirada")
                arac.Musait = true;

            db.SaveChanges();
            TempData["Mesaj"] = "Kiralama güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var kiralama = db.Kiralamalar.Find(id);
            if (kiralama == null) return HttpNotFound();

            return View(kiralama);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var kiralama = db.Kiralamalar.Find(id);
            if (kiralama == null) return HttpNotFound();


            if (kiralama.Durum == "Kirada")
            {
                var arac = db.Araclar.Find(kiralama.AracID);
                arac.Musait = true;
            }

            db.Kiralamalar.Remove(kiralama);
            db.SaveChanges();
            TempData["Mesaj"] = "Kiralama silindi.";
            return RedirectToAction("Index");
        }


        private void ListeleriHazirla()
        {
            ViewBag.Musteriler = new SelectList(db.Musteriler.OrderBy(m => m.AdSoyad).ToList(), "MusteriID", "AdSoyad");

            var musaitAraclar = db.Araclar.Where(a => a.Musait == true).ToList()
                .Select(a => new { a.AracID, Ad = a.Plaka + " - " + a.Marka + " " + a.Model + " (" + a.GunlukUcret + " TL/gün)" });
            ViewBag.Araclar = new SelectList(musaitAraclar, "AracID", "Ad");
        }
    }
}
