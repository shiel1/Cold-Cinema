using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ActorClass = ColdCinema.Models.Entities.Actor;

namespace ColdCinema.Views.WebPages
{
    public partial class EditPreferences : System.Web.UI.Page
    {
        public string durationIsChecked = "", isDisabled = "";
        public int minValue = 60, maxValue = 180;
        public long userID;

        public List<TMDbEntity> userSelections;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null) Response.Redirect("HomePage.aspx");

            userID = long.Parse(Session["UserID"].ToString());

            // Slider Messages:
            durationSuccessMessage.Visible = false;
            durationFailMessage.Visible = false;
            durationFirstTime.Visible = false;

            // Genres Messages:
            genresSuccessMessage.Visible = false;
            genresFailMessage.Visible = false;
            genresFirstTime.Visible = false;

            // Actors Messages:
            actorsSuccessMessage.Visible = false;
            actorsFailMessage.Visible = false;
            actorsFirstTime.Visible = false;


            if (bool.TryParse(Request.QueryString["discoverNoData"], out bool parsedDiscoverNoData) && parsedDiscoverNoData)
                LackOfDataDiv.Style.Add("display", "block");


            if (!IsPostBack)
            {
                LoadPreferences();
            }
        }


        private void LoadPreferences()
        {
            userSelections = EditPreferencesController.GetUserTMDbSelection(userID);
            LoadSlider();
            LoadGenres();
            LoadActors();
        }

        private void LoadSlider()
        {
            PreferredDuration preferredDuration = EditPreferencesController.GetDurationPreferences(userID);
            if (preferredDuration != null)
            {
                durationFirstTime.Visible = false;
                if (preferredDuration.UpperBorder == 600)
                {
                    durationIsChecked = "checked=\"checked\"";
                    isDisabled = "disabled=\"disabled\"";
                }
                else
                {
                    durationIsChecked = "";
                    isDisabled = "";
                    minValue = preferredDuration.LowerBorder;
                    maxValue = preferredDuration.UpperBorder;
                }
            }
            else
            {
                // Default Settings: the user is not yet registered in this section
                durationFirstTime.Text = $"Here you can select your preferred duration (or runtime) in minutes!";
                durationFirstTime.Visible = true;

                durationIsChecked = "";
                isDisabled = "";
                minValue = 60;
                maxValue = 180;
            }
        }

        private void LoadGenres()
        {
            // Using Polymorphism to determine what entities match type 'Genre'
            List<Genre> userGenres = new List<Genre>();
            foreach (TMDbEntity entity in userSelections)
                if (entity is Genre genre)
                    userGenres.Add(genre);
           
            if (userGenres.Count <= 0)
            {
                // Default Settings: the user is not yet registered in this section
                genresFirstTime.Text = $"Here you can select your preferred genres!";
                genresFirstTime.Visible = true;
            }
            else genresFirstTime.Visible = false;

            // Convert the Lists to a JSON array for the front-end. Has id, name, and checkedMark values.
            List<Genre> allGenres = EditPreferencesController.GetGenres();
            string genresJson = GenreListToJson(allGenres, userGenres);

            // Send this JSON to the front-end via script registration on startup
            ClientScript.RegisterStartupScript(this.GetType(), "LoadGenresScript", $"var genresArr = {genresJson}; loadGenres();", true);
        }

        private void LoadActors()
        {
            // Using Polymorphism to determine what entities match type 'Actor'
            List<ActorClass> userActors = new List<ActorClass>();
            foreach (TMDbEntity entity in userSelections)
                if (entity is ActorClass actor)
                    userActors.Add(actor);

            if (userActors.Count <= 0)
            {
                // Default Settings: the user is not yet registered in this section
                actorsFirstTime.Text = $"Here you can select your favorite actors! *Up to 20*";
                actorsFirstTime.Visible = true;
            }
            else actorsFirstTime.Visible = false;

            // Convert the list to a JSON array for the front-end. Has id, name, and profile_path values.
            string savedActorsJson = ActorListToJson(userActors);

            // Send this list to the front-end via script registration on startup
            ClientScript.RegisterStartupScript(this.GetType(), "LoadActorsScript", $" loadActors({savedActorsJson});", true);
        }

        protected void SaveDuration_Click(object sender, EventArgs e)
        {
            int minMinutes = 0, maxMinutes = 600;

            if (Request.Form["no-preference"] == null)
            {
                minMinutes = int.Parse(Request.Form["min-slider"].ToString());
                maxMinutes = int.Parse(Request.Form["max-slider"].ToString());
            }

            if (EditPreferencesController.SavePreferredDuration(userID, minMinutes, maxMinutes))
            {
                durationSuccessMessage.Text = $"Successfully saved preferred duration!";
                durationSuccessMessage.Visible = true;
            }
            else
            {
                durationFailMessage.Text = $"Failed to update duration information!";
                durationFailMessage.Visible = true;
            }
            LoadPreferences();
        }

        protected void SaveGenres_Click(object sender, EventArgs e)
        {
            int genresCount = EditPreferencesController.GetGenres().Count;
            List<int> userSelectedGenres = new List<int>();

            for (int i = 0; i < genresCount; i++)
            {
                string currentName = $"genre_{i}";
                string genreValue = Request.Form[currentName];

                if (genreValue != null) userSelectedGenres.Add(int.Parse(genreValue));
            }
            
            if (EditPreferencesController.SavePreferredGenres(userID, userSelectedGenres))
            {
                genresSuccessMessage.Text = $"Successfully saved preferred genres!";
                genresSuccessMessage.Visible = true;
            }
            else
            {
                genresFailMessage.Text = $"Failed to update genres information!";
                genresFailMessage.Visible = true;
            }
            LoadPreferences();
        }

        protected void SaveActors_Click(object sender, EventArgs e)
        {
            List<int> userSelectedActors = new List<int>();
            for (int i = 0; i < 20; i++)
            {
                string currentName = $"actor_{i}";
                string actorValue = Request.Form[currentName];
                if (actorValue != null)
                {
                    string[] actorFieldsArr = actorValue.Split('_');
                    string actorName = actorFieldsArr[0];
                    int actorID = int.Parse(actorFieldsArr[1]);
                    string actorProfilePath = actorFieldsArr[2];

                    // Check if the actor already exists in tblActors
                    if (!EditPreferencesController.IsActorExists(actorID))
                        EditPreferencesController.AddActor(actorID, actorName, actorProfilePath); // If the actor doesn't exist, add the actor to tblActors

                    userSelectedActors.Add(actorID);
                }
            }

            // Save the selected actors to tblUserActors
            if (EditPreferencesController.SaveUserActors(userID, userSelectedActors))
            {
                actorsSuccessMessage.Text = "Successfully saved preferred actors!";
                actorsSuccessMessage.Visible = true;
            }
            else
            {
                actorsFailMessage.Text = "Failed to save preferred actors!";
                actorsFailMessage.Visible = true;
            }
            LoadPreferences();
        }


        // Helper method to convert tblGenres DataTable to JSON format
        private string GenreListToJson(List<Genre> genres, List<Genre> userGenres)
        {
            List<object> crossRefGenres = new List<object>();

            foreach (Genre genre in genres)
                crossRefGenres.Add(new { id = genre.TMDbID, name = genre.EntityName, checkedMark = ContainsGenreList(userGenres, genre) });

            return Newtonsoft.Json.JsonConvert.SerializeObject(crossRefGenres);
        }

        // Helper method to convert tblUserActors DataTable to JSON format
        private string ActorListToJson(List<ActorClass> actors)
        {
            List<object> actorsSelection = new List<object>();

            foreach (ActorClass actor in actors)
                actorsSelection.Add(new { id = actor.TMDbID, name = actor.EntityName, profile_path = actor.ActorProfilePath });

            return Newtonsoft.Json.JsonConvert.SerializeObject(actorsSelection);
        }

        private bool ContainsGenreList(List<Genre> genres, Genre genre)
        {
            foreach (Genre g in genres) if (g.TMDbID == genre.TMDbID) return true;
            return false;
        }
    }  
}