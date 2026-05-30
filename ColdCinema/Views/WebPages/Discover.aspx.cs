using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ColdCinema.Controllers.DiscoverController;

namespace ColdCinema.Views.WebPages
{
    public partial class Discover : System.Web.UI.Page
    {
        private long userID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
                Response.Redirect("Login.aspx?discoverLogin=true");

            if (!IsPostBack)
            {
                userID = long.Parse(Session["UserID"].ToString());

                if(!DiscoverController.InitDiscoverSystem(userID, out (bool, bool, bool) discoverCompatibility))
                {

                    if (!discoverCompatibility.Item1)
                        Response.Redirect("EditPreferences.aspx?discoverNoData=true");

                    if (!discoverCompatibility.Item2)
                        Response.Redirect("SearchResults.aspx?discoverNoData=true");

                }
            
                LoadRecommendedData();
                LoadGenreSpesificData();
                LoadRatedMoviesData();
            }


        }

        private void LoadRecommendedData()
        {
            RecommendedRepeater.DataSource = DiscoverController.MainDiscoverManager(1);
            RecommendedRepeater.DataBind();
        }

        private void LoadGenreSpesificData()
        {
            var genresDiscoverData = ((List<Genre>, List<List<MovieMatchPercent>>))DiscoverController.MainDiscoverManager(2);


            genreName1.InnerText = genresDiscoverData.Item1[0].EntityName;
            Genre1Repeater.DataSource = genresDiscoverData.Item2[0];
            Genre1Repeater.DataBind();

            genreName2.InnerText = genresDiscoverData.Item1[1].EntityName;
            Genre2Repeater.DataSource = genresDiscoverData.Item2[1];
            Genre2Repeater.DataBind();

            genreName3.InnerText = genresDiscoverData.Item1[2].EntityName;
            Genre3Repeater.DataSource = genresDiscoverData.Item2[2];
            Genre3Repeater.DataBind();
        }

        private void LoadRatedMoviesData()
        {
            RatedRepeater.DataSource = DiscoverController.MainDiscoverManager(3);
            RatedRepeater.DataBind();
        }
    }
}