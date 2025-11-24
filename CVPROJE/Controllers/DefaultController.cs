using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CVPROJE.Models.Entity;

namespace CVPROJE.Controllers
{
    [AllowAnonymous]
    public class DefaultController : Controller
    {
        // GET: Default
        DbCvEntities1 cv = new DbCvEntities1();
        public ActionResult Index()
        {
            var degerler = cv.TblHakkımda.ToList();
            return View(degerler);
        }
        public PartialViewResult SosyalMedya()
        {
            var sosyalmedya = cv.TblSosyalMedya.ToList();
            return PartialView(sosyalmedya);
        }
        public PartialViewResult Deneyim()
        {
            var deneyimler =cv.TblDeneyimlerim.ToList();
            return PartialView(deneyimler);
        }
        public PartialViewResult Egitim()
        {
            var egitimler = cv.TblEğitim.ToList();
            return PartialView(egitimler);
        }
        public PartialViewResult Yetenekler()
        {
            var yetenekler = cv.TblYetenek.ToList();
            return PartialView(yetenekler);
        }
        public PartialViewResult Hobilerim()
        {
            var hobilerim = cv.TblHobilerim.ToList();
            return PartialView(hobilerim);
        }
        public PartialViewResult Sertifikalarım()
        {
            var sertifikalarım = cv.TblSertifikalarım.ToList();
            return PartialView(sertifikalarım);
        }
        [HttpGet]
        public PartialViewResult İletisim()
        {
            return PartialView();
        }
        [HttpPost]
        public PartialViewResult İletisim(Tblİletisim t)
        {
            t.Tarih=DateTime.Parse(DateTime.Now.ToShortDateString());
            cv.Tblİletisim.Add(t);
            cv.SaveChanges();
            return PartialView();
        }
    }
}