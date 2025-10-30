using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Online_Shop
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            //apply exception handling for entire project
            GlobalFilters.Filters.Add(new HandleErrorAttribute());
        }
        protected void Session_Start()
        {
            Session["uname"] = null;
        }
    }
}
