using PromotersPortalApp.Controllers;
using PromotersPortalApp.PromotersPortalReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PromotersPortalApp.Views.WebPages
{
    public partial class PromotersLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoginError.Text = "";
            }

            if (Session["IsLoggedIn"] != null)
            {
                Response.Redirect("PromotersDashboard.aspx");
            }
        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            long? userID = LoginController.PromoterLogin(username, email, password);

            if (userID != null)
            {
                Company company = LoginController.GetCompanyByUserId((long)userID);
                if (company != null)
                {
                    // Successful login, redirect to homepage
                    Session["IsLoggedIn"] = true;
                    Session["UserID"] = userID;
                    Session["CompanyID"] = company.CompanyID;
                    Session["CompanyName"] = company.CompanyName;
                    Session["Username"] = username;

                    Response.Redirect("PromotersDashboard.aspx");
                }
                else LoginError.Text = "This account does not tie to any existing company!";
            }
            else LoginError.Text = "One of the login details are incorrect!";

        }
    }
}