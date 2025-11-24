using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CVPROJE.Models.Entity;
using CVPROJE.Repositories;
namespace CVPROJE.Controllers
{
    public class İletisimController : Controller
    {
        // GET: İletisim
        GenericRepository<Tblİletisim> repo =  new GenericRepository<Tblİletisim> ();
        public ActionResult Index()
        {
            var mesajlar = repo.List();
            return View(mesajlar);
        }
    }
}