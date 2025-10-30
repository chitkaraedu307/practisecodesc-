using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace routedemo.Controllers
{
    public class ManagerController : Controller
    {

        [Route("second/{id}")]
        // GET: Manager
        //[Route("mph/mystudent/data")]
        public  string Index(string id)
        {
            return "Manager function called"+id;
        }
    }
}