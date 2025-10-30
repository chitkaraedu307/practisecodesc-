using Online_Shop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace Online_Shop.Controllers
{
    public class HomeController : Controller
    {

        public ViewResult Index()
        {
            ViewData["a"] = "100";
            ViewData["b"] = "200";

            ViewBag.m = 100;

            TempData["p"] = "Testing Fam!!";
            TempData.Keep();
            return View();
        }

        public ViewResult About()
        {
            ViewBag.m = 100;


            return View();
        }

        public ViewResult Student()
        {
            return View();
        }

        public ViewResult Countries()
        {
            string[] countries = { "India", "Canada", "Japan", "Swiz" };
            ViewData["d"] = countries;
            ViewBag.m = countries;
            return View();
        }

        [HttpGet]
        public JsonResult Json()
        {
            return Json(new { Name = "John Smith", ID = 4, DateOfBirth = new DateTime(1999, 12, 31) }, JsonRequestBehavior.AllowGet);
        }

        public FileResult textfile()
        {

            string contentType = "text/plain";
            string filepath = @"C:\Users\harshit.kaundal2\Documents\create database metageeks.txt";
            return File(filepath, contentType);
        }

        public FileResult pdffile()
        {

            string contentType = "application/pdf";
            string filepath = @"C:\Users\harshit.kaundal2\Downloads\Module_2 User defined Datatype.pdf";
            return File(filepath, contentType);

        }

        public FileResult pdffileDownloader()
        {

            string contentType = "application/pdf";
            string filepath = @"C:\Users\harshit.kaundal2\Downloads\Module_2 User defined Datatype.pdf";
            return File(filepath, contentType, "WALLA.pdf");

        }


        public RedirectResult RedirectToOtherSite()
        {
            return Redirect("https://www.chitkara.edu.in/");
        }

        public RedirectToRouteResult RedirectToAction()
        {
            return RedirectToAction("Student");
        }

        public RedirectToRouteResult RedirectToRoute()
        {
            return RedirectToRoute(new { controller = "Home", action = "Index" });
        }

        public HttpStatusCodeResult UnauthorizedStatusCode()
        {
            return new HttpStatusCodeResult(HttpStatusCode.Unauthorized, "You are not authorized to access this controller action.");
        }


        public EmptyResult Empty()
        {
            return new EmptyResult();
        }

        public JavaScriptResult hellojs()
        {
            string a = "alert('this is alert')";
            return JavaScript(a);
        }

        public PartialViewResult par()
        {
            return PartialView();
        }
        [ActionName("hw")]

        public string helloWorld()
        {
            return "Welcome to The asp.net mvc";
        }

        [ActionName("con")] //Alias for Method

        public ViewResult contactus()
        {
            return View("contactus");
        }

        [NonAction] //Cannot be Calles From The Browser

        public string GetStudent()
        {
            return "Wallaha";
        }
        [HttpGet]
        public ActionResult Add()
        {

            return View();
        }

        [HttpPost]
public ActionResult Add(string t1,string t2)
        {
            int res = Convert.ToInt32(t1)+ Convert.ToInt32(t2);
            ViewBag.Data = res;
            return View();
        }

        [HttpGet]
        public ActionResult Assignment()
        {
            int[] data = { 3, 45, 43, 3, 23 };
            ViewBag.arr = data;

            return View();
        }

        [HttpPost]
        public ActionResult Assignment(FormCollection f)
        {
            

            ViewBag.i = int.Parse(f["t3"]);
            ViewBag.name = f["t4"];

            return View();
        }



        public ViewResult ShowStudent()
        {
            List<Student> students = new List<Student>();

            students.Add(new Student() { Sid = 1, Sname = "Raj", Class = 10, TotalMarks = 900 });
            students.Add(new Student() { Sid = 2, Sname = "Simran", Class = 10, TotalMarks = 880 });
        students.Add(new Student() { Sid = 3, Sname = "Amit", Class = 9, TotalMarks = 850 });
        students.Add(new Student() { Sid = 4, Sname = "Priya", Class = 11, TotalMarks = 920 });
        students.Add(new Student() { Sid = 5, Sname = "Karan", Class = 12, TotalMarks = 870 });
        students.Add(new Student() { Sid = 6, Sname = "Neha", Class = 10, TotalMarks = 910 });
        students.Add(new Student() { Sid = 7, Sname = "Vikram", Class = 9, TotalMarks = 830 });





            return View(students);
        }



    }
}