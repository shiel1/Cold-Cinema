using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Company
    {
        public long CompanyID { get; set; }          // fldCompanyID
        public string CompanyName { get; set; }     // fldCompanyName
        public long RepresentativeID { get; set; } // fldRepresentativeID
        public int MovieCount { get; set; }

        // Foreign key relationships
        public User User { get; set; } // One-to-one with User

        // One-to-Many Relationship
        public List<Movie> Movies { get; set; }



        public Company() { }
        public Company(string companyName, long representativeID, long? companyID = null)
        {
            if (companyID == null) this.CompanyID = Models.Classes.MainModel.GetRandomID("tblCompanies", "fldCompanyID");
            else this.CompanyID = (long)companyID;

            CompanyName = companyName;
            RepresentativeID = representativeID;
        }



        public void LinkUser()
        {
            this.User = UsersModel.GetUserByUserID(this.RepresentativeID);
        }

        public void SetMovies()
        {
            this.Movies = MoviesModel.GetMoviesListByCompanyID(this.CompanyID);
            this.MovieCount = this.Movies.Count;
        }
    }
}