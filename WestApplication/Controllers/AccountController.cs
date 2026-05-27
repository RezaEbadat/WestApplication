using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataLayer.Repositories;
using DataLayer.Context;
using DataLayer.Servicies;
using DataLayer.ViewModels;
using System.Web.Security;

namespace WestApplication.Controllers
{
    public class AccountController : Controller
    {
        private ILoginRepository loginRepository;
        MyContext db = new MyContext();
        public AccountController()
        {
            loginRepository = new LoginRepository(db);
        }
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginViewModel login,string ReturnUrl="/")
        {
            if (ModelState.IsValid)
            {
                if (loginRepository.IsExistUser(login.UserName, login.Password))
                {
                    FormsAuthentication.SetAuthCookie(login.UserName, login.RememberMe);
                    return Redirect(ReturnUrl);
                }
                else
                    ModelState.AddModelError("UserName", "کاربر مورد نظر یافت نشد");
            }
            return View(login);
        }
        public ActionResult signout()
        {
            FormsAuthentication.SignOut();
            return Redirect("/");
        }
    }
}