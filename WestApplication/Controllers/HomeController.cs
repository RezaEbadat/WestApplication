using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataLayer.Repositories;
using DataLayer.Context;
using DataLayer.Servicies;
namespace WestApplication.Controllers
{
    public class HomeController : Controller
    {
        MyContext db = new MyContext();
        private IPageRepository pageRepository;
        public HomeController()
        {
            pageRepository = new PageRepository(db);
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Slider()
        {
            return PartialView(pageRepository.PageInSlider());
        }
    }
}