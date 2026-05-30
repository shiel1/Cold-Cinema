using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ColdCinema.Controllers.XmlSettlementsParser;

namespace ColdCinema.Views.WebPages
{
    public partial class ManageTheaters : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || int.Parse(Session["RoleID"].ToString()) != 6)
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in or RoleID do not match
            }

            // Set every control message to be hidden
            deleteSuccess.Visible = false;
            deleteFail.Visible = false;

            if (!IsPostBack)
            {
                LoadTheaters();
            }
        }


        protected void LoadTheaters()
        {
            List<Theater> theaters = ManageTheatersController.GetAllTheaters();

            existingTheatersRepeater.DataSource = theaters;
            existingTheatersRepeater.DataBind();
        }


        protected void ManageTheater_Command(object sender, CommandEventArgs e)
        {
            long theaterID = long.Parse(e.CommandArgument.ToString());
            Session["TheaterToEdit"] = theaterID;
            Response.Redirect("EditTheater.aspx");
        }


        protected void DeleteTheater_Command(object sender, CommandEventArgs e)
        {
            long theaterID = long.Parse(e.CommandArgument.ToString());
            if (ManageTheatersController.DeleteTheater(theaterID))
            {
                deleteSuccess.Text = "Successfully deleted the following theater: " + theaterID;
                deleteSuccess.Visible = true;
                LoadTheaters();
            }
            else
            {
                deleteFail.Text = "Failed to delete theater!";
                deleteFail.Visible = true;
            }
        }


        protected void NewTheater_Click(object sender, EventArgs e)
        {
            Response.Redirect("NewTheater.aspx");
        }
    }
}