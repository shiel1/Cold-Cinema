using ColdCinema.Controllers;
using ColdCinema.DAL;
using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class MainMP : System.Web.UI.MasterPage
    {
        public string jsArr = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            SqlitePragma.InitTesterFunc();

            if (Session["UserID"] != null)
            {
                GuestLinks.Visible = false;

                sessionMessage.Visible = true;
                LoggedInWelcome.Visible = true;
                sessionMessage.Text = String.Empty;

                int roleID = int.Parse(Session["RoleID"].ToString());

                if (roleID == 6)
                {
                    AdminLinks.Visible = true;
                    sessionMessage.Text = $"<i class=\"fa-solid fa-user-tie\"></i>  Welcome Admin {Session["Username"]}!";
                }
                else if (roleID == 5)
                {
                    TheaterManagerLinks.Visible = true;
                    sessionMessage.Text = $"<i class=\"fa-solid fa-clapperboard\"></i>  Welcome Theater Manager {Session["Username"]}!";
                }
                else if (roleID == 4)
                {
                    SupportTeamLinks.Visible = true;
                    sessionMessage.Text = $"<i class=\"fa-solid fa-comments\"></i>  Welcome Support Team {Session["Username"]}!";
                }
                else if (roleID == 3)
                {
                    CompanyPromoterLinks.Visible = true;
                    sessionMessage.Text = $"<i class=\"fa-solid fa-handshake\"></i>  Welcome Company Promoter {Session["Username"]}!";
                }
                else if (roleID == 2)
                {
                    UserLinks.Visible = true;
                    sessionMessage.Text = $"<i class=\"fa-solid fa-heart\" style=\"color: #ff7070;\"></i>  Welcome {Session["Username"]}!";
                }
            }
            else
            {
                GuestLinks.Visible = true;


                AdminLinks.Visible = false;
                TheaterManagerLinks.Visible = false;
                SupportTeamLinks.Visible = false;
                CompanyPromoterLinks.Visible = false;
                UserLinks.Visible = false;

                LoggedInWelcome.Visible = false;
                sessionMessage.Visible = false;
                sessionMessage.Text = String.Empty;
            }

            int onlinecount = Application["totalOnline"] == null ? 0 : int.Parse(Application["totalOnline"]?.ToString());
            onlineCount.Text = $"<i class=\"fa-solid fa-circle fa-fade fa-sm\" style=\"color: #50f782;\"></i>  {onlinecount} now online!";

            assignLocalMovies();
        }

        private void assignLocalMovies()
        {
            List<int> movieIDs = MainMPController.GetMovieIDsList();
            string jsArray = "[" + string.Join(", ", movieIDs) + "]";
            jsArr = jsArray;
        }
    }
}