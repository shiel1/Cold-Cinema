using ColdCinema.Controllers;
using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
	public partial class SelectMovie : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
            Session["ScreeningID"] = null;

            if (!IsPostBack)
            {
                BindTheaters();
            }
        }

        private void BindTheaters()
        {
            theaterSelect.DataSource = SchedulerManagerController.GetAllTheaters();// CHANGE!!!
            theaterSelect.DataBind();
        }

        protected void BtnSelectTheater_Click(object sender, EventArgs e)
        {
            // get selected theater from the <select> element
            string theaterIdStr = theaterSelect.SelectedValue;
            if (long.TryParse(theaterIdStr, out long theaterID))
            {
                theaterSelect.SelectedValue = theaterIdStr;
                LoadMovieSection(theaterID);
                movieSection.Visible = true; // Show the schedule part
            }
        }

        private void LoadMovieSection(long theaterID)
        {
            DateTime start = DateTime.Now;
            DateTime end = DateTime.Today.AddDays(7); // Midnight exactly 7 days from today
            List<Screening> screenings = SelectMovieController.GetAllScreeningsOfTheater(theaterID, start, end);

            string jsBlock = $@"
                {GenerateDaysArrayJs()}
                {SerializeScreeningsToMovieSchedule(screenings)}
                populateSection(daysArr, movieScheduleArr);
            ";

            ClientScript.RegisterStartupScript(this.GetType(), "LoadMovieSectionScript", jsBlock, true);
        }

        protected void BtnBuyTickets_Click(object sender, EventArgs e)
        {
            if (SelectedScreening.Value == "") return;
            Session["ScreeningID"] = SelectedScreening.Value;
            Response.Redirect("PurchaseTickets.aspx");
        }

        private string SerializeScreeningsToMovieSchedule(List<Screening> screenings)
        {
            // Build 7-day structure (Today + next 6 days)
            var dayBuckets = new List<List<Screening>>(new List<Screening>[7]);
            DateTime today = DateTime.Today;

            // Initialize each bucket
            for (int i = 0; i < 7; i++)
                dayBuckets[i] = new List<Screening>();

            // Place screenings in the correct bucket (0 = Today, 1 = +1 Day, ..., 6 = +6 Days)
            foreach (var screening in screenings)
            {
                int dayIndex = (screening.ScreeningTime.Date - today).Days;
                if (dayIndex >= 0 && dayIndex < 7)
                {
                    dayBuckets[dayIndex].Add(screening);
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("const movieScheduleArr = [");

            for (int day = 0; day < 7; day++)
            {
                sb.Append("[");

                var dayScreenings = dayBuckets[day];
                var moviesOnDay = dayScreenings
                    .GroupBy(s => s.MovieID)
                    .OrderBy(g => g.Key);

                foreach (var movieGroup in moviesOnDay)
                {
                    var firstScreening = movieGroup.First();
                    string title = firstScreening.Movie?.EntityName?.Replace("\"", "\\\"") ?? "Unknown Title";

                    var screeningItems = movieGroup
                        .OrderBy(s => s.ScreeningTime)
                        .Select(s => $"{{ id: '{s.ScreeningID}', time: \"{s.ScreeningTime.ToString("HH:mm", CultureInfo.InvariantCulture)}\" }}");

                    sb.Append($"{{ title: \"{title}\", screenings: [{string.Join(",", screeningItems)}] }},");
                }

                if (dayScreenings.Any())
                    sb.Length--; // remove trailing comma

                sb.Append("],");
            }

            sb.Length--; // remove trailing comma after last day
            sb.Append("];");

            return sb.ToString();
        }


        private string GenerateDaysArrayJs()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("const daysArr = [");

            for (int i = 0; i < 7; i++)
            {
                if (i == 0) sb.Append("'Today'");
                else
                {
                    string dateStr = DateTime.Today.AddDays(i).ToString("dd/MM/yy", CultureInfo.InvariantCulture);
                    sb.Append($", '{dateStr}'");
                }
            }

            sb.Append("];");
            return sb.ToString();
        }
    }
}