using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Asp.Net
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack) {
                ViewState["c"] = 0;
                ListBox1.Items.Add("India");
                ListBox1.Items.Add("Canada");
            }
            ListBox1.Items.Add("UK");
        }
        
        
        protected void Button1_Click(object sender, EventArgs e)
        {
            Session["c"] = (int)Session["c"] + 1;
            Label1.Text = Session["c"].ToString();

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Application["ctr"] = (int)Application["ctr"] + 1;
            Label2.Text = Application["ctr"].ToString();

        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            ViewState["c"] = (int)ViewState["c"] + 1;
            Label3.Text = ViewState["c"].ToString();
         
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("Registration.aspx?a=raj&b=india");
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            HttpCookie ht = new HttpCookie("hi");
            ht["uname"] = "shabri";
            ht["pwd"] = "god knows";
            Response.Cookies.Add(ht);
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            HttpCookie ht = Request.Cookies["hi"];
            Label4.Text = ht["uname"].ToString();
            Label4.Text += ht["pwd"].ToString();


        }
    }
}