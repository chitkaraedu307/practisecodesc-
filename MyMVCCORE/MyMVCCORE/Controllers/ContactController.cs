using Microsoft.AspNetCore.Mvc;
using MyMVCCORE.Models;

namespace MyMVCCORE.Controllers
{
    public class ContactController : Controller
    {
        ContactDBContext db;
       Repos r;
        public ContactController(IConfiguration c,Repos res)
        {
            db=new ContactDBContext(c);
            r = res;
        }

        
        public IActionResult Index()
        {
            var res = db.Mycontacts.ToList();
            var data = HttpContext.Session.GetString("uid");
            return View(res);
        }
        [HttpGet]

        public IActionResult AddContact()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddContact(Mycontact con)
        {
            if (ModelState.IsValid)
            {
                db.Mycontacts.Add(con);
                var res = db.SaveChanges();
                ViewBag.msg = "Contact Added Successfully";

            }
            return View();
        }
        public IActionResult Detail()
        {
            var id = Convert.ToInt32(Request.Query["cid"]);
            //var res = db.Mycontacts.Find(id);
            var res = r.Search<Mycontact>(id);
            return View(res);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string uid, string pwd)
        {
            if (uid == "admin" && pwd == "india")
            {
                HttpContext.Session.SetString("u", uid);
                return RedirectToAction("Index");
            }

            ViewData["err"] = "Invalid Credentails";
            return View();
        }



    }
}
