using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session.Clear();

            Application.Lock();
            if (Application["totalOnline"] != null)
                Application["totalOnline"] = (int)Application["totalOnline"] - 1;
            Application.UnLock();

            Response.Redirect("HomePage.aspx");
        }
    }
}