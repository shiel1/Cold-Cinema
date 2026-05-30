using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class PreferredDuration
    {
        public long UserID { get; set; }       // fldUserID
        public int LowerBorder { get; set; }  // fldLowerBorder (nullable)
        public int UpperBorder { get; set; } // fldUpperBorder (nullable)

        // Foreign key relationships
        public User User { get; set; } // Many-to-one with User (unused)



        public PreferredDuration() { }
        public PreferredDuration(long userID, int lowerBorder = 0, int upperBorder = 600)
        {
            this.UserID = userID;
            this.LowerBorder = lowerBorder;
            this.UpperBorder = upperBorder;
        }



        public void LinkUser(long userID)
        {
            this.User = UsersModel.GetUserByUserID(userID);
        }
    }
}