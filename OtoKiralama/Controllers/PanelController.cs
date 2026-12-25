using System;
using System.Linq;
using System.Web.Mvc;
using OtoKiralama.Models;

namespace OtoKiralama.Controllers
{

    public class PanelController : Controller
    {
        OtoKiralamaEntities db = new OtoKiralamaEntities();

        [HttpGet]
        public ActionResult Kirala(int id)
        {
            if (Session["MusteriID"] == null)
            {
                TempData["Hata"] = "Araç kiralamak için giriş yapmalısınız.";
                return RedirectToAction("Giris", "Hesap");
            }

            var arac = db.Araclar.Find(id);
            if (arac == null || arac.Musait == false)
                return HttpNotFound();

            ViewBag.Arac = arac;
            return View(new Kiralama { AracID = id, AlisTarihi = DateTime.Today, TeslimTarihi = DateTime.Today.AddDays(1) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Kirala(Kiralama input)
        {
            if (Session["MusteriID"] == null)
                return RedirectToAction("Giris", "Hesap");

            var arac = db.Araclar.Find(input.AracID);
            if (arac == null || arac.Musait == false)
                return HttpNotFound();

            if (input.AlisTarihi < DateTime.Today)
                ModelState.AddModelError("AlisTarihi", "Alış tarihi bugünden önce olamaz.");

            if (input.TeslimTarihi <= input.AlisTarihi)
                ModelState.AddModelError("TeslimTarihi", "Teslim tarihi alış tarihinden sonra olmalı.");

            if (!ModelState.IsValid)
            {
                ViewBag.Arac = arac;
                return View(input);
            }


            input.MusteriID = (int)Session["MusteriID"];
            input.ToplamUcret = (input.TeslimTarihi - input.AlisTarihi).Days * arac.GunlukUcret;
            input.Durum = "Beklemede";

            db.Kiralamalar.Add(input);
            db.SaveChanges();

            TempData["Mesaj"] = "Kiralama talebiniz alındı. Admin onayladığında durum 'Kirada' olacak.";
            return RedirectToAction("Kiralamalarim");
        }


        [HttpGet]
        public ActionResult Kiralamalarim()
        {
            if (Session["MusteriID"] == null)
                return RedirectToAction("Giris", "Hesap");

            int musteriId = (int)Session["MusteriID"];
            ViewBag.Musteri = db.Musteriler.Find(musteriId);


            var kiralamalar = db.Kiralamalar
                .Include("Arac")
                .Where(k => k.MusteriID == musteriId)
                .OrderByDescending(k => k.KiralamaID)
                .ToList();

            return View(kiralamalar);
        }
    }
}
