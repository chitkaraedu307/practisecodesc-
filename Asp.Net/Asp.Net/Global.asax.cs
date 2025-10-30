using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace Asp.Net
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            //when the application is started
            Application["ctr"] = 0;
        }
        protected void Application_End(object sender, EventArgs e)
        {//wen you stop the server

        }
        protected void Application_Error(object sender, EventArgs e)
        {//when the application encounters error
        }
        protected void Session_Start(object sender, EventArgs e)
        {//when you run the page
            //when the users logs in
            Session["c"] = 0;
        }
        protected void Session_End(object sender, EventArgs e)
        {
           // when the user logs out
        }

    }
}