using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class Login : System.Web.UI.Page
    {
        public bool discoverRedirect = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            // Optional: Clear any previous error messages on initial load
            if (!IsPostBack)
            {
                LoginError.Text = "";
            }

            if (Session["UserID"] != null)
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if already logged in
            }

            string discoverLogin = Request.QueryString["discoverLogin"];
            discoverRedirect = bool.TryParse(discoverLogin, out bool parsedDiscoverLogin) && parsedDiscoverLogin;
        }

        protected void LoginButton_Click(object sender, EventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            long? userID = LoginController.LogInRequest(username, email, password);

            if (userID != null)
            {
                User user = LoginController.GetUserInfo((long)userID);

                // Successful login, redirect to homepage
                Session["UserID"] = user.UserID;
                Session["Username"] = user.Username;
                Session["Email"] = user.Email;
                Session["RoleID"] = user.RoleID;

                Application.Lock();
                if (Application["totalOnline"] == null) Application["totalOnline"] = 0;
                Application["totalOnline"] = (int)Application["totalOnline"] + 1;
                Application.UnLock();

                if (discoverRedirect)
                    Response.Redirect("Discover.aspx");
                else
                    Response.Redirect("HomePage.aspx"); // Redirect to homepage
            }
            else
            {
                // Invalid login, show error
                LoginError.Text = "One of the login details are incorrect!";
            }
        }
    }
}