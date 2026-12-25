using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OtoKiralama.Guvenlik;
using OtoKiralama.Models;

namespace OtoKiralama.Controllers
{

    public class AraclarController : Controller
    {
        OtoKiralamaEntities db = new OtoKiralamaEntities();

        [HttpGet]
        public ActionResult Index(string arama, string durum)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var araclar = db.Araclar.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
                araclar = araclar.Where(a => a.Plaka.Contains(arama) || a.Marka.Contains(arama) || a.Model.Contains(arama));

            if (durum == "musait")
                araclar = araclar.Where(a => a.Musait == true);
            else if (durum == "kirada")
                araclar = araclar.Where(a => a.Musait == false);

            ViewBag.Arama = arama;
            ViewBag.Durum = durum;
            return View(araclar.OrderBy(a => a.Marka).ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            return View(new Arac { Yil = 2024, Musait = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Arac arac, HttpPostedFileBase resim)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            AracKontrol(arac, resim);

            if (db.Araclar.Any(a => a.Plaka == arac.Plaka))
                ModelState.AddModelError("Plaka", "Bu plaka zaten kayıtlı.");

            if (!ModelState.IsValid)
                return View(arac);

            if (resim != null && resim.ContentLength > 0)
                arac.ResimYolu = ResimKaydet(resim);

            db.Araclar.Add(arac);
            db.SaveChanges();
            TempData["Mesaj"] = "Araç eklendi.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var arac = db.Araclar.Find(id);
            if (arac == null) return HttpNotFound();

            return View(arac);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Arac input, HttpPostedFileBase resim)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var arac = db.Araclar.Find(input.AracID);
            if (arac == null) return HttpNotFound();

            AracKontrol(input, resim);

            if (db.Araclar.Any(a => a.Plaka == input.Plaka && a.AracID != input.AracID))
                ModelState.AddModelError("Plaka", "Bu plaka başka bir araçta kayıtlı.");

            if (!ModelState.IsValid)
            {
                input.ResimYolu = arac.ResimYolu;
                return View(input);
            }


            arac.Marka = input.Marka;
            arac.Model = input.Model;
            arac.Plaka = input.Plaka;
            arac.Yil = input.Yil;
            arac.GunlukUcret = input.GunlukUcret;
            arac.Musait = input.Musait;


            if (resim != null && resim.ContentLength > 0)
                arac.ResimYolu = ResimKaydet(resim);

            db.SaveChanges();
            TempData["Mesaj"] = "Araç güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var arac = db.Araclar.Find(id);
            if (arac == null) return HttpNotFound();

            return View(arac);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["AdminID"] == null)
                return RedirectToAction("AdminGiris", "Hesap");

            var arac = db.Araclar.Find(id);
            if (arac == null) return HttpNotFound();


            if (db.Kiralamalar.Any(k => k.AracID == id))
            {
                TempData["Hata"] = "Bu araca ait kiralama kayıtları var. Önce kiralamaları silmelisiniz.";
                return RedirectToAction("Index");
            }

            db.Araclar.Remove(arac);
            db.SaveChanges();
            TempData["Mesaj"] = "Araç silindi.";
            return RedirectToAction("Index");
        }


        private void AracKontrol(Arac arac, HttpPostedFileBase resim)
        {
            if (string.IsNullOrWhiteSpace(arac.Marka))
                ModelState.AddModelError("Marka", "Marka boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(arac.Model))
                ModelState.AddModelError("Model", "Model boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(arac.Plaka))
                ModelState.AddModelError("Plaka", "Plaka boş bırakılamaz.");

            if (arac.Yil < 1990 || arac.Yil > DateTime.Now.Year + 1)
                ModelState.AddModelError("Yil", "Yıl 1990 ile " + (DateTime.Now.Year + 1) + " arasında olmalı.");

            if (arac.GunlukUcret < 100)
                ModelState.AddModelError("GunlukUcret", "Günlük ücret en az 100 TL olmalı.");

            if (resim != null && resim.ContentLength > 0)
            {
                string resimHatasi = ResimYardimcisi.Kontrol(resim);
                if (resimHatasi != null)
                    ModelState.AddModelError("ResimYolu", resimHatasi);
            }
        }


        private string ResimKaydet(HttpPostedFileBase resim)
        {
            string dosyaAdi = ResimYardimcisi.YeniDosyaAdi(resim);
            resim.SaveAs(Server.MapPath("~/Content/AracResimleri/" + dosyaAdi));
            return "~/Content/AracResimleri/" + dosyaAdi;
        }
    }
}
