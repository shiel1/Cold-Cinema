using System;
using System.Collections.Generic;
using MovieClass = ColdCinema.Models.Entities.Movie; // Creating an alias
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ColdCinema.Controllers;
using Newtonsoft.Json;

namespace ColdCinema.Views.WebPages
{
    public partial class HomePage : System.Web.UI.Page
    {
        public string movieDataPasser, screeningDataPasser;
        public bool isLoggedIn;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Retrieve the ScreeningID from the HiddenField
            string screeningId = ScreeningIDHF.Value;

            if (!string.IsNullOrEmpty(screeningId))
            {
                // Store the ScreeningID in the session
                Session["ScreeningID"] = screeningId;

                // Redirect to the PurchaseTickets page
                Response.Redirect("PurchaseTickets.aspx");
            }

            LoadHomePageMovies();
            LoadTopRatedMovies();
        }

        private void LoadHomePageMovies()
        {
            isLoggedIn = Session["UserID"] != null;

            if (!isLoggedIn)
            {
                var recentMovies = HomePageController.GetRecentMovies();
                var movieData = recentMovies.Select(m => new {
                    TMDbID = m.TMDbID,
                    Company = m.Company.CompanyName
                });

                movieDataPasser = Newtonsoft.Json.JsonConvert.SerializeObject(movieData);
                screeningDataPasser = "null"; // no screening data for non-logged-in users
            }
            else
            {
                var screenings = HomePageController.GetSuggestedScreenings(long.Parse(Session["UserID"].ToString()));
                var screeningData = screenings.Select(s => new {
                    ScreeningID = s.ScreeningID.ToString(),
                    MovieID = s.Movie.TMDbID,
                    Company = s.Movie.Company.CompanyName
                });

                screeningDataPasser = Newtonsoft.Json.JsonConvert.SerializeObject(screeningData);
                movieDataPasser = "null"; // no movie data needed here
            }
        }

        private void LoadTopRatedMovies()
        {
            List<MovieClass> topRatedMovies = HomePageController.GetTopRatedMovies();
            TopRatedRepeater.DataSource = topRatedMovies;
            TopRatedRepeater.DataBind();
        }
    }
}