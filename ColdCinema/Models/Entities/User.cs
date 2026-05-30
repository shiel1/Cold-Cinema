using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class User
    {
        public long UserID { get; set; }                    //fldUserID
        public string Username { get; set; }               // fldUsername
        public string Password { get; set; }              // fldPassword
        public string Email { get; set; }                // fldEmail
        public int RoleID { get; set; }                 // fldRoleID
        public DateTime RegistrationDate { get; set; } //fldRegistrationDate (nullable) = Current Date
        public string City { get; set; }              // fldCity (nullable)
        public bool Status { get; set; }             // fldStatus = 1

        // Foreign key relationships
        public Role Role { get; set; }                            // Many-to-one with Role
        public PreferredDuration PreferredDuration { get; set; } // One-to-one with PreferredDuration (fldPreferredDuration)

        // Many-to-many relationships
        public List<Genre> SelectedGenres { get; set; }            // Many-to-many with tblGenres
        public List<Actor> SelectedActors { get; set; }           // Many-to-many with tblActors
        public List<Movie> SavedMovies { get; set; }             // Many-to-many with tblMovies
        public List<PaymentMethod> PaymentMethods { get; set; } // Many-to-many with tblPaymentMethod
        public List<Ticket> Tickets { get; set; }              // Many-to-many with tblTickets

        // One-to-many relationships
        public List<Rating> Ratings { get; set; } // One-to-many with tblRatings



        public User() { }
        public User(string username, string password, string email, int roleID = 2, DateTime? registrationDate = null, string city = null, long? userID = null)
        {
            if (userID == null) this.UserID = Models.Classes.MainModel.GetRandomID("tblUsers", "fldUserID");
            else this.UserID = (long)userID;

            this.Username = username;
            this.Password = password;
            this.Email = email;
            this.RoleID = roleID;
            this.City = city;

            this.RegistrationDate = registrationDate == null ? DateTime.Now : (DateTime)registrationDate;
            this.Status = true; // = 1

            // Initialize lists
            this.SelectedGenres = new List<Genre>();
            this.SelectedActors = new List<Actor>();
            this.SavedMovies = new List<Movie>();
            this.PaymentMethods = new List<PaymentMethod>();
            this.Tickets = new List<Ticket>();
            this.Ratings = new List<Rating>();
        }



        public void LinkRole(int roleID = 2)
        {
            Role tempRole = RolesModel.GetRoleByRoleID(roleID);
            if (tempRole == null)
            {
                this.RoleID = 2;
                this.Role = RolesModel.GetRoleByRoleID(2);
            }
            else
            {
                this.RoleID = roleID;
                this.Role = tempRole;
            }
        }
        public void LinkDuration()
        {
            this.PreferredDuration = PreferredDurationModel.GetPreferredDuration(this.UserID);
        }
        public void LinkGenres()
        {
            this.SelectedGenres = GenresModel.GetUserGenresAsList(this.UserID);
        }
        public void LinkActors()
        {
            this.SelectedActors = ActorsModel.GetUserActorsAsList(this.UserID);
        }
        public void LinkRating()
        {
            this.Ratings = RatingsModel.GetRatingListByUser(this.UserID);
        }
        public void SetDuration(int lowerBorder = 0, int upperBorder = 600)
        {
            if (this.PreferredDuration == null) this.PreferredDuration = new PreferredDuration(this.UserID, lowerBorder, upperBorder);
            else
            {
                this.PreferredDuration.LowerBorder = lowerBorder;
                this.PreferredDuration.UpperBorder = upperBorder;
            }
        }
        public void AddGenre(Genre genre)
        {
            if (!SelectedGenres.Contains(genre))
            {
                SelectedGenres.Add(genre);
            }
        }
        public void AddActor(Actor actor)
        {
            if (!SelectedActors.Contains(actor))
            {
                SelectedActors.Add(actor);
            }
        }
        public void AddMovies(Movie movie)
        {
            if (!SavedMovies.Contains(movie))
            {
                SavedMovies.Add(movie);
            }
        }
        public void AddPaymentMethod(PaymentMethod paymentMethod)
        {
            if (!PaymentMethods.Contains(paymentMethod))
            {
                PaymentMethods.Add(paymentMethod);
            }
        }
        public void AddTicket(Ticket ticket)
        {
            if (!Tickets.Contains(ticket))
            {
                Tickets.Add(ticket);
            }
        }
        public void AddRatings(Rating rating)
        {
            if (!Ratings.Contains(rating))
            {
                Ratings.Add(rating);
            }
        }
    }
}