using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Rating
    {
        public long UserID { get; set; }       // fldUserID
        public int MovieID { get; set; }      // fldMovieID
        public int RatingValue { get; set; } // fldRating

        // Foreign key relationships
        public User User { get; set; }    // Many-to-one with User
        public Movie Movie { get; set; } // Many-to-one with DiscoverMovie



        public Rating() { }
        public Rating(long userID, int movieID, int ratingValue)
        {
            UserID = userID;
            MovieID = movieID;
            RatingValue = ratingValue;
        }



        public void LinkUser(long userID)
        {
            this.User = UsersModel.GetUserByUserID(userID);
        }
        public void LinkMovie(int movieID)
        {
            this.Movie = MoviesModel.GetMovieByMovieID(movieID);
        }
    }
}