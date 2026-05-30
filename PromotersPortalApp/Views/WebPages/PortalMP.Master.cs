using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PromotersPortalApp.Views.WebPages
{
    public partial class PortalMP : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] != null)
            {
                GuestLink.Visible = false;
                LoggedInLink1.Visible = true;
                LoggedInLink2.Visible = true;
            }
            else
            {
                GuestLink.Visible = true;
                LoggedInLink1.Visible = false;
                LoggedInLink2.Visible = false;
            }
        }

        protected void LogoutBTN_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("PromotersDashboard.aspx");
        }
    }
}