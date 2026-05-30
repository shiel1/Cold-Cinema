using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace ColdCinema.Views.WebPages
{
    public partial class SchedulerManager : System.Web.UI.Page
    {
        public class ScreeningJsonItem
        {
            public string day { get; set; }
            public string time { get; set; }
            public string movieId { get; set; }
            public int duration { get; set; }
        }

        public class ScheduledRecord
        {
            public int MovieID { get; set; }
            public DateTime StartTime { get; set; } // exact start datetime
            public int DurationMinutes { get; set; }
            public string Title { get; set; }
            public string Poster { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || (int.Parse(Session["RoleID"].ToString()) != 6 && int.Parse(Session["RoleID"].ToString()) != 5))
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in or RoleID do not match
            }

            long? theaterID = null;
            if (int.Parse(Session["RoleID"].ToString()) == 5)
            {
                theaterID = SchedulerManagerController.GetTheaterIDByManager(long.Parse(Session["UserID"].ToString()));
                if (theaterID == null) Response.Redirect("RequestSupport.aspx");
            }

            if (!IsPostBack)
            {
                if (theaterID == null)
                {
                    // bind theaters to repeater
                    theaterSelect.DataSource = SchedulerManagerController.GetAllTheaters();
                    theaterSelect.DataBind();
                }
                else
                {
                    // bind one theater to repeater
                    List<Theater> theaterDataStructure = new List<Theater> { SchedulerManagerController.GetOneTheater((long)theaterID) };
                    theaterSelect.DataSource = theaterDataStructure;
                    theaterSelect.DataBind();
                }
            }
        }

        protected void SelectTheater_Click(object sender, EventArgs e)
        {
            // get selected theater from the <select> element
            string theaterIdStr = theaterSelect.SelectedValue;
            if (long.TryParse(theaterIdStr, out long theaterID))
            {
                // load halls for the selected theater
                List<Hall> halls = SchedulerManagerController.GetAllHalls(theaterID);
                HallRadioList.DataSource = halls;
                HallRadioList.DataTextField = "HallNumber";
                HallRadioList.DataValueField = "HallID";
                HallRadioList.DataBind();
                HallPanel.Visible = true;

                theaterSelect.SelectedValue = theaterIdStr;
            }
        }

        protected void SelectHall_Click(object sender, EventArgs e)
        {
            if (HallRadioList.SelectedValue != "")
            {
                SetRecordsInTimetable();
                BindMovieBank();
            }
        }

        private void SetRecordsInTimetable()
        {
            int hallID = int.Parse(HallRadioList.SelectedValue);
            // load scheduled records for the hall and build timetable grid
            List<Screening> screenings = SchedulerManagerController.GetScreeningByHallID(hallID);
            List<ScheduledRecord> records = ConvertScreeningsToRecord(screenings);
            SetScheduleData(records);
            TimetableLiteral.Text = GenerateTimetableHtml(records);
            TimetablePanel.Visible = true;
        }

        private void BindMovieBank()
        {
            MovieRepeater.DataSource = SchedulerManagerController.GetAllMovies();
            MovieRepeater.DataBind();
            MovieBankPanel.Visible = true;
        }

        private void SetScheduleData(List<ScheduledRecord> records)
        {
            var simplifiedList = records.Select(record => new
            {
                day = record.StartTime.ToString("yyyy-MM-dd"),
                time = record.StartTime.ToString("HH:mm"),
                movieId = record.MovieID.ToString(),
                duration = record.DurationMinutes
            }).ToList();

            // Serialize to JSON
            string rawJson = System.Text.Json.JsonSerializer.Serialize(simplifiedList);

            // Assign to the hidden field
            scheduleData.Value = rawJson;
        }

        /// <summary>
        /// Generates an HTML table representing the timetable.
        /// x-axis: days from tomorrow to 7 days later.
        /// y-axis: hours from 14:00 to 00:00 in half-hour increments.
        /// It also pins scheduled records in the correct cell.
        /// </summary>
        /// <param name="records">List of scheduled records for the hall.</param>
        /// <returns>HTML string for the timetable.</returns>
        private string GenerateTimetableHtml(List<ScheduledRecord> records)
        {
            StringBuilder sb = new StringBuilder();
            DateTime startDay = DateTime.Today.AddDays(1); // tomorrow
            DateTime endDay = startDay.AddDays(7);

            // define time slots: from 14:00 to 00:00, half-hour increments
            TimeSpan startTime = new TimeSpan(14, 0, 0);
            TimeSpan endTime = new TimeSpan(24, 0, 0);  // midnight
            List<TimeSpan> timeSlots = new List<TimeSpan>();
            for (TimeSpan t = startTime; t < endTime; t = t.Add(new TimeSpan(0, 30, 0)))
            {
                timeSlots.Add(t);
            }

            sb.Append("<table class='timetable-grid'>");
            // header row: days
            sb.Append("<tr><th>Time</th>");
            for (DateTime day = startDay; day < endDay; day = day.AddDays(1))
            {
                sb.AppendFormat("<th>{0:MMM dd}</th>", day);
            }
            sb.Append("</tr>");

            // for each time slot, create a row
            foreach (TimeSpan slot in timeSlots)
            {
                sb.Append("<tr>");
                sb.AppendFormat("<td>{0:hh\\:mm}</td>", slot);
                // create a cell for each day
                for (DateTime day = startDay; day < endDay; day = day.AddDays(1))
                {
                    // generate a unique cell id using day and time (for drag/drop events)
                    string cellId = "cell_" + day.ToString("yyyyMMdd") + "_" + slot.ToString("hhmm");
                    // check if a scheduled record exists for this day and time
                    // (for simplicity, we assume a record belongs to a cell if its startTime equals the day+slot; in practice you might need to calculate ranges)
                    ScheduledRecord rec = records.Find(r => r.StartTime.Date == day.Date && r.StartTime.TimeOfDay.Hours == slot.Hours && r.StartTime.TimeOfDay.Minutes == slot.Minutes);
                    string cellContent = "";
                    if (rec != null)
                    {
                        // display the movie title and span across cells based on duration (simplified: assume duration in minutes / 30 = colspan)
                        int colspan = rec.DurationMinutes / 30;
                        cellContent = string.Format("<div class=\"movie-item schedule-item\" data-movieid='{0}' data-day='{1}' data-time='{2}'> <div class=\"movie-info\"><span class=\"movie-title\">{3} </span><span class=\"movie-runtime\">({4} min)</span></div></div>",
                            rec.MovieID, rec.StartTime.ToString("yyyy-MM-dd"), rec.StartTime.ToString("HH:mm"), rec.Title, rec.DurationMinutes);
                    }
                    sb.AppendFormat("<td id='{0}' data-day='{1}' data-time='{2}' ondragover='allowDrop(event)' ondrop='dropMovie(event, \"{1}\", \"{2}\")' data-occupied='{3}'>",
                        cellId, day.ToString("yyyy-MM-dd"), slot.ToString(@"hh\:mm"), string.IsNullOrEmpty(cellContent) ? "false" : "true");
                    sb.Append(cellContent);
                    sb.Append("</td>");
                }
                sb.Append("</tr>");
            }
            sb.Append("</table>");
            return sb.ToString();
        }


        private List<ScheduledRecord> ConvertScreeningsToRecord(List<Screening> screenings)
        {
            List<ScheduledRecord> scheduledRecords = new List<ScheduledRecord>();
            foreach (Screening screening in screenings)
            {
                ScheduledRecord rec = new ScheduledRecord
                {
                    MovieID = screening.MovieID,
                    StartTime = screening.ScreeningTime,
                    DurationMinutes = screening.Length,
                    Title = screening.Movie.EntityName,
                    Poster = screening.Movie.PosterPath
                };
                scheduledRecords.Add(rec);
            }

            return scheduledRecords;
        }


        protected void SaveConfiguration_Click(object sender, EventArgs e)
        {
            int hallID = int.Parse(HallRadioList.SelectedValue);

            string scheduleJson = scheduleData.Value;
            List<Screening> screenings = ParseScheduleJson(scheduleJson, hallID, (Decimal)58.5);

            if (SchedulerManagerController.InsertScreenings(hallID, screenings))
            {
                // now pass newTheater to your business logic or data layer
                StatusLabel.Text = "Updated all records!";
            }
            else StatusLabel.Text = "Faild to updated the records.";

            SetRecordsInTimetable();
        }


        public static List<Screening> ParseScheduleJson(string scheduleJson, int hallId, decimal price)
        {
            string cleanedJson = scheduleJson.Replace("&quot;", "\"");

            // Remove any trailing commas that may break the JSON parser
            cleanedJson = Regex.Replace(cleanedJson, ",(?=\\s*\\})", "");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            List<ScreeningJsonItem> items = System.Text.Json.JsonSerializer.Deserialize<List<ScreeningJsonItem>>(cleanedJson, options);

            List<Screening> result = new List<Screening>();

            foreach (var item in items)
            {
                // Combine day and time into DateTime
                DateTime screeningTime = DateTime.ParseExact($"{item.day} {item.time}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                // Create Screening instance
                int movieID = int.Parse(item.movieId);
                Screening screening = new Screening(movieID, hallId, screeningTime, item.duration, price);

                result.Add(screening);
            }

            return result;
        }
    }
}