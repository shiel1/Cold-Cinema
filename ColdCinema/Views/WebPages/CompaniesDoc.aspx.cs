using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class CompaniesDoc : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            List<Company> companies = ManageCompaniesController.GetAllCompanies();
            rptCompanies.DataSource = companies;
            rptCompanies.DataBind();
        }
    }
}