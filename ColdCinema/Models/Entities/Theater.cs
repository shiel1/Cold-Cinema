using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Theater
    {
        public long TheaterID { get; set; }          //fldTheaterID
        public string TheaterName { get; set; }     // fldTheaterName
        public string Location { get; set; }       // fldLocation
        public string TheaterPhoto { get; set; }  // fldTheaterPhoto (nullable)
        public long TheaterManagerID { get; set; } // fldTheaterManagerID (nullable)
        public int HallCount { get; set; }      //fldHallCount 
        public int TotalCapacity { get; set; } // fldTotalCapacity (nullable)

        // Foreign key relationships
        public User TheaterManager { get; set; } // Many-to-one with User

        // One-to-many relationships
        public List<Hall> Halls { get; set; }            // One-to-many with tblHalls



        public Theater() { }
        public Theater(string theaterName, string location, long theaterManagerID, string theaterPhoto = "../Images/SourceLibrary/defaultLocation.jpg", int hallCount = 0, int totalCapacity = 0, long? theaterID = null)
        {
            if (theaterID == null) this.TheaterID = Models.Classes.MainModel.GetRandomID("tblTheaters", "fldTheaterID");
            else this.TheaterID = (long)theaterID;

            this.TheaterName = theaterName;
            this.Location = location;
            this.TheaterPhoto = theaterPhoto;
            this.TheaterManagerID = theaterManagerID;
            this.HallCount = hallCount;
            this.TotalCapacity = totalCapacity;

            this.TheaterManager = UsersModel.GetUserByUserID(this.TheaterID);

            // Initialize list
            this.Halls = new List<Hall>();
        }


        public void LinkHalls()
        {
            this.Halls = HallsModel.GetTheaterHalls(this.TheaterID);
        }
        public void AddHall(Hall hall)
        {
            if (!Halls.Contains(hall))
            {
                Halls.Add(hall);
            }
        }        
    }
}