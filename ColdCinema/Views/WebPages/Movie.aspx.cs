using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using MovieClass = ColdCinema.Models.Entities.Movie; // Creating an alias
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class Movie : System.Web.UI.Page
    {
        public bool isLoggedin = false, isValidMovie = false;
        public int TMDbID = 0;
        public MovieClass movie = new MovieClass();
        public decimal avgRating = 0;
        public string jsRatingArr = "[]";

        protected void Page_Load(object sender, EventArgs e)
        {
            SaveMessage.Visible = false;

            if (Session["UserID"] == null)
                GuestWarningDiv.Style.Add("display", "block");
            else isLoggedin = true;

            if (!isLoggedin || Session["RoleID"].ToString() != "6") soap_2_day.Visible = false;

            string movieId = Request.QueryString["movieId"];
            if (int.TryParse(movieId, out int id))
            {
                if (!MovieController.IsExistsByID(id))
                    InvalidIDWarningDiv.Style.Add("display", "block");
                else
                {
                    movie = MovieController.GetMovieByMovieID(id);
                    isValidMovie = true;
                }
                TMDbID = id;
            }

            ClientScript.GetPostBackEventReference(this, string.Empty);

            LoadCompany();
            LoadAvgRating();
            if (!IsPostBack)
                LoadRating();

            // Check if RateBtn clicked after post back
            string eventTarget = Request["__EVENTTARGET"];
            if (IsPostBack && eventTarget == "RateBtn")
            {
                RateBtnFunc();
            }
        }
        

        private void LoadCompany()
        {
            if (isValidMovie && movie.Company != null)
                companyName.InnerText = movie.Company.CompanyName;
            else companyName.InnerText = "No Information";
        }

        private void LoadAvgRating()
        {
            if (isValidMovie && movie.Ratings != null)
            {
                movie.LinkRatings();
                movie.CalculateAverageRating();
                avgRating = movie.AverageRating;
                ratingValue.InnerText = Math.Round(avgRating * 10, 1).ToString() + "%";
                ratingCount.InnerText = movie.RatingCount.ToString();

                LoadRatingGraph();
            }
            else
            {
                ratingValue.InnerText = "N/A";
                ratingCount.InnerText = "No";
            }
        }

        private void LoadRatingGraph()
        {
            List<Rating> ratingList = movie.Ratings;
            List<int> ratingValueList = ratingList.Select(r => r.RatingValue).ToList();

            int[] ratingCounts = new int[10]; // Array with 10 elements, each representing a total count of ratings from 1 to 10
            foreach (var ratingValue in ratingValueList)
                ratingCounts[ratingValue - 1]++;

            string jsArray = "[" + string.Join(", ", ratingCounts) + "]";
            jsRatingArr = jsArray;
        }

        private void LoadRating()
        {
            if (isLoggedin && isValidMovie)
            {
                int previuseRating = MovieController.GetUserRatingInMovie(long.Parse(Session["UserID"].ToString()), TMDbID);
                if (previuseRating > 0)
                    selectedRating.Value = previuseRating.ToString();
                loggedUserRating.Style.Add("display", "flex");
            }
            else
            {
                loggedUserRating.Style.Add("display", "none");
            }
        }

        private void RateBtnFunc()
        {
            if (isLoggedin && isValidMovie)
            {
                SaveMessage.Text = "Fail";
                if (int.TryParse(selectedRating.Value.ToString(), out int parsedRating))
                    if (parsedRating > 0 && parsedRating <= 10)
                        if (MovieController.SaveUserRatingInMovie(long.Parse(Session["UserID"].ToString()), TMDbID, parsedRating))
                            SaveMessage.Text = "Success";
                SaveMessage.Visible = true;

                LoadAvgRating();
            }
        }
    }
}