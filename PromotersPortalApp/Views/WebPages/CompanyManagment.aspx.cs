using PromotersPortalApp.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PromotersPortalApp.Views.WebPages
{
    public partial class CompanyManagment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] == null)
            {
                Response.Redirect("PromotersDashboard.aspx");
            }

            UpdateError.Visible = false;

            if (!IsPostBack)
                LoadCompany();
        }

        private void LoadCompany()
        {
            CompanyIdSpan.InnerText = Session["CompanyID"].ToString();
            CompanyNameSpan.InnerText = Session["CompanyName"].ToString();
        }

        protected void UpdateButton_Click(object sender, EventArgs e)
        {
            string companyName = NameTextBox.Text.Trim();
            if (CompanyManagmentController.UpdateCompanyName(long.Parse(Session["CompanyID"].ToString()), companyName))
            {
                Session["CompanyName"] = companyName;
                LoadCompany();
            }
            else
            {
                UpdateError.Text = "Failed to update your company name.";
                UpdateError.Visible = true;
            }
        }
    }
}