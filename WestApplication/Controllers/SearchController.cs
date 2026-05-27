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
    public class SearchController : Controller
    {
        private IPageRepository pageRepository;
        MyContext db = new MyContext();
        public SearchController()
        {
            pageRepository = new PageRepository(db);
        }
        // GET: Search
        public ActionResult Index(string q)
        {
            ViewBag.name = q;
            return View(pageRepository.SearchPage(q));
        }
    }
}