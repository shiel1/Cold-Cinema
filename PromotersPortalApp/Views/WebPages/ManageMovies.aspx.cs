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
    public partial class ManageMovies : System.Web.UI.Page
    {
        public List<Movie> movies = new List<Movie>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] == null)
            {
                Response.Redirect("PromotersDashboard.aspx");
            }

            deleteDiv.Style.Add("display", "none");

            deleteSuccess.Visible = false;
            deleteFail.Visible = false;


            if (Session["CompanyID"] != null)
            {
                CompanyIdSpan.InnerText = Session["CompanyID"].ToString();
                CompanyNameSpan.InnerText = Session["CompanyName"]?.ToString();

                movies = ManageMoviesController.GetMoviesByCompanyID(long.Parse(Session["CompanyID"].ToString()));
            }


            if (!IsPostBack)
            {
                LoadData(movies);
            }
        }

        private void LoadData(List<Movie> movieList)
        {          
            MoviesRepeater.DataSource = movieList;
            MoviesRepeater.DataBind();           
        }

        protected void NewMovie_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddMovie.aspx");
        }

        protected void MoreInfo_Command(object sender, CommandEventArgs e)
        {
            int tmdbID = int.Parse(e.CommandArgument.ToString());
            Response.Redirect($"https://localhost:44328/Views/WebPages/Movie.aspx?movieId={tmdbID}");
        }

        protected void DeleteMovie_Command(object sender, CommandEventArgs e)
        {
            string commandText = e.CommandArgument.ToString();
            char[] seperator = { '_', '_' };
            string[] values = commandText.Split(seperator);

            int tmdbID = int.Parse(values[0]);
            hiddenTMDbIDField.Value = tmdbID.ToString();

            string posterPath = values[2];
            deleteImage.Src = posterPath;

            string title = values[4];
            deleteTitle.InnerText = title;
           
            deleteDiv.Style.Add("display", "flex");
        }

        protected void ConfirmDelete_Click(object sender, EventArgs e)
        {
            int tmdbID = int.Parse(hiddenTMDbIDField.Value);

            if (ManageMoviesController.DeleteMovie(tmdbID))
            {
                deleteSuccess.Text = $"Successfully deleted movie: {tmdbID}.";
                deleteSuccess.Visible = true;

                LoadData(movies);
            }
            else
            {
                deleteFail.Text = $"Failed to delete movie: {tmdbID}.";
                deleteFail.Visible = true;
            }

            hiddenTMDbIDField.Value = "";
            deleteDiv.Style.Add("display", "none");
        }

        protected void CancelDelete_Click(object sender, EventArgs e)
        {
            hiddenTMDbIDField.Value = "";
            deleteDiv.Style.Add("display", "none");
        }


        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                // Filter movies based on the search query
                var filteredMovies = movies.Where(m => (m.EntityName + m.Description + m.ReleaseDate).ToLower().Contains(searchQuery)).ToList();

                // Bind the filtered list to the Repeater
                LoadData(filteredMovies);
            }
            else
            {
                // If search query is empty, show all movies
                LoadData(movies);
            }
        }

        protected void BtnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadData(movies);
        }

    }
}