using PromotersPortalApp.Controllers;
using PromotersPortalApp.PromotersPortalReference;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PromotersPortalApp.Views.WebPages
{
    public partial class AddMovie : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] == null || Session["CompanyID"] == null)
            {
                Response.Redirect("PromotersDashboard.aspx");
            }

            addSuccess.Visible = false;
            addFail.Visible = false;

            LoadCompany();
            LoadGenres();
        }

        private void LoadCompany()
        {
            CompanyIdSpan.InnerText = Session["CompanyID"].ToString();
            CompanyNameSpan.InnerText = Session["CompanyName"].ToString();
        }



        private void LoadGenres()
        {
            DataTable dtGenres = AddMovieController.GetGenresTable();

            // Convert the DataTable to a JSON array for the front-end. Has id, name, and checkedMark values.
            string genresJson = GenreDataTableToJson(dtGenres);

            // Send this JSON to the front-end via script registration on startup
            ClientScript.RegisterStartupScript(this.GetType(), "LoadGenresScript", $"var genresArr = {genresJson};", true);
        }

        // Helper method to convert tblGenres DataTable to JSON format
        private string GenreDataTableToJson(DataTable dt)
        {
            List<object> genres = new List<object>();
            foreach (DataRow row in dt.Rows)
                genres.Add(new { id = row["fldTMDbID"], name = row["fldGenreName"] });
            return Newtonsoft.Json.JsonConvert.SerializeObject(genres);
        }



        protected void SaveMovie_Click(object sender, EventArgs e)
        {
            if (selectedTMDBId.Value == "")
            {                
                addFail.Text = $"Select a movie first!";
                addFail.Visible = true;
                return;
            }

            string posterPath = selectedPosterPath.Value;
            if (posterPath == "../Images/defaultMovie.jpg") posterPath = "../Images/SourceLibrary/defaultMovie.jpg";


            if (AddMovieController.AddMovie(int.Parse(selectedTMDBId.Value), selectedTitle.Value, int.Parse(selectedRuntime.Value),
                selectedReleaseDate.Value, long.Parse(Session["CompanyID"].ToString()), selectedDescription.Value,
                posterPath, ParseGenreString(selectedGenres.Value).ToArray(),
                ParseActorString(selectedActors.Value).ToArray()))
            {
                addSuccess.Text = $"Successfully saved movie information!";
                addSuccess.Visible = true;
            }
            else
            {
                addFail.Text = $"Failed to add movie information! It is likely because this movie already exists in our database.";
                addFail.Visible = true;
            }

            selectedTMDBId.Value = "";
        }


        public static List<Genre> ParseGenreString(string genreString)
        {
            // Split the genre string based on "}, " which separates each actor
            string[] genreEntries = genreString.Split(new string[] { "}, " }, StringSplitOptions.None);
            List<Genre> genres = new List<Genre>();

            foreach (string entry in genreEntries)
            {
                // Clean up any extra characters and trim whitespace
                string cleanedEntry = entry.Replace("{", "").Replace("}", "").Trim();

                // Split the fields based on commas
                string[] genreData = cleanedEntry.Split(',');

                // Initialize variables
                int id = 0;
                string name = "";

                // Loop through each key-value pair
                foreach (string data in genreData)
                {
                    string[] keyValue = data.Split(':');
                    if (keyValue.Length == 2)
                    {
                        string key = keyValue[0].Trim();
                        string value = keyValue[1].Trim();

                        // Assign values based on keys
                        if (key == "id") id = int.Parse(value);
                        else if (key == "name") name = value;
                    }
                }

                // Create a new Genre object and add to the list
                Genre genre = new Genre()
                {
                    TMDbID = id,
                    EntityName = name
                };
                genres.Add(genre);
            }
            return genres;
        }


        public static List<Actor> ParseActorString(string actorString)
        {
            // Split the actor string based on "}, " which separates each actor
            string[] actorEntries = actorString.Split(new string[] { "}, " }, StringSplitOptions.None);
            List<Actor> actors = new List<Actor>();

            foreach (string entry in actorEntries)
            {
                // Clean up any extra characters and trim whitespace
                string cleanedEntry = entry.Replace("{", "").Replace("}", "").Trim();

                // Split the fields based on commas
                string[] actorData = cleanedEntry.Split(',');

                // Initialize variables
                int id = 0;
                string name = "";
                string profilePath = "../Images/default-profile.jpg"; // default path if not available

                // Loop through each key-value pair
                foreach (string data in actorData)
                {
                    string[] keyValue = data.Split(':');
                    if (keyValue.Length == 2)
                    {
                        string key = keyValue[0].Trim();
                        string value = keyValue[1].Trim();

                        // Assign values based on keys
                        if (key == "id") id = int.Parse(value);
                        else if (key == "name") name = value;
                        else if (key == "profile_path") profilePath = value != "null" ? value : profilePath;
                    }
                }

                // Create a new Actor object and add to the list
                Actor actor = new Actor()
                {
                    TMDbID = id,
                    EntityName = name,
                    ActorProfilePath = profilePath
                };
                actors.Add(actor);
            }

            return actors;
        }
    }
}