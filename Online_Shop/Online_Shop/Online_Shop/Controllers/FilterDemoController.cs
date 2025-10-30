using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Online_Shop.Controllers
{
    public class FilterDemoController : Controller
    {
        // GET: FilterDemo

        [Authorize                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               ]
        public ViewResult DisplayData()
        {

            string[] data = { "india", "canada", "uk" };

            return View(data);
        }

        [OutputCache(Duration = 10)]
        public String output()
        {
            return DateTime.Now.ToString();
        }

        [HandleError(View ="Errorpage",ExceptionType =typeof(DivideByZeroException))]
        public String Exceptiondemo()
        {
            throw new DivideByZeroException();

            return DateTime.Now.ToString();
        }

    }
}