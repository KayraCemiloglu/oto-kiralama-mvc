using System.Linq;
using System.Web.Mvc;
using OtoKiralama.Models;

namespace OtoKiralama.Controllers
{
    public class HomeController : Controller
    {
        OtoKiralamaEntities db = new OtoKiralamaEntities();


        [HttpGet]
        public ActionResult Index(string arama, string sirala, int? enFazlaUcret)
        {
            var araclar = db.Araclar.Where(a => a.Musait == true);

            if (!string.IsNullOrEmpty(arama))
                araclar = araclar.Where(a => a.Marka.Contains(arama) || a.Model.Contains(arama));

            if (enFazlaUcret != null)
                araclar = araclar.Where(a => a.GunlukUcret <= enFazlaUcret);

            if (sirala == "ucuz")
                araclar = araclar.OrderBy(a => a.GunlukUcret);
            else if (sirala == "pahali")
                araclar = araclar.OrderByDescending(a => a.GunlukUcret);
            else if (sirala == "yeni")
                araclar = araclar.OrderByDescending(a => a.Yil);
            else
                araclar = araclar.OrderBy(a => a.Marka);



            ViewBag.Arama = arama;
            ViewBag.Sirala = sirala;
            ViewBag.EnFazlaUcret = enFazlaUcret;
            return View(araclar.ToList());
        }
    }
}
