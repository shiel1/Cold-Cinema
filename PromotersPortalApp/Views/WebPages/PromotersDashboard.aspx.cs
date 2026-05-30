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
    public partial class PromotersDashboard : System.Web.UI.Page
    {
        public int _movieCount = 0;
        public decimal _avgRate = 0;
        public int _rank = 0;
        public int _startRank = 0;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] != null)
            {
                GuestView.Visible = false;
                PromoterView.Visible = true;
                LoadStats();
            }
            else
            {
                GuestView.Visible = true;
                PromoterView.Visible = false;
            }
        }

        private void LoadStats()
        {
            (int, decimal, int, List<Movie>, int) stats = DashboardController.GetStatistics((long)Session["CompanyID"]);

            _movieCount = stats.Item1;
            MovieCount.InnerText = _movieCount.ToString();
            

            _avgRate = Math.Round(stats.Item2, 1);
            AverageRate.InnerText = _avgRate.ToString();

            _rank = stats.Item3;
            Rank.InnerText = _rank.ToString();

            MoviesRepeater.DataSource = stats.Item4;
            MoviesRepeater.DataBind();

            _startRank = stats.Item5;
        }
    }
}