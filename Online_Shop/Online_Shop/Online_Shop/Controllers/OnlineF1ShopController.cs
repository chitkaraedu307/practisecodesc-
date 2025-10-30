using Online_Shop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Online_Shop.Controllers
{
    public class OnlineF1ShopController : Controller
    {

        OnlineShopEntities db = new OnlineShopEntities();
        // GET: Online_F1_Shop
        public ActionResult Home()
        {

            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(Register r)
        {
            var res = (from t in db.Registers
                      where t.uname == r.uname && t.password == r.password
                      select t).Count();
            if (res > 0)//if login is success
            {
                Session["uname"] = r.uname;
                return RedirectToAction("Product");
            }
            else
            {
                ViewData["err"] = "invalid username or password";
            }


                return View();
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(Register frm)
        {
            //Register r = new Register();
            //r.uname = frm["t1"];
            //r.password = frm["t2"];
            //r.gender = Convert.ToBoolean(frm["t3"]);
            //r.DOB = DateTime.Parse(frm["t4"]);
            //r.email = frm["t5"];
            //r.nationality = frm["t6"];

            if (ModelState.IsValid)
            {
                db.Registers.Add(frm);
                int i = db.SaveChanges();
                if (i > 0)
                {
                    ViewData["a"] = "Register is Success";
                }
            }
            return View();


        }
        public ActionResult Product()
        {
            var res = from t in db.products
                      select t;

            return View(res.ToList());
        }
        public ActionResult Buy(string pid)
        {

            if (Session["Uname"] == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                var res = (from t in db.products
                           where t.pid == pid
                           select t).FirstOrDefault();
                TempData["t"] = res;
                TempData.Keep();
                

                return View(res);
            }
        }
        [HttpPost]
        public ActionResult Buy(FormCollection f)
        {
            userorder u = new userorder();
            u.username = Session["uname"].ToString();
            u.qty = int.Parse(f["qty"]);
            u.transdate = DateTime.Now;
            u.pid = Request.QueryString["pid"];
            db.userorders.Add(u);
            int i = db.SaveChanges();
            if (i > 0)
            {
                ViewData["u"] = "order placed succesfully!!!!!";
            }

            return View(TempData["t"]);
        }
        public ActionResult Logout()
        {
            Session["uname"] = null;
            return RedirectToAction("Login");
        }
        public ActionResult ContactUs()

        {
            return View();
        }


    }
}