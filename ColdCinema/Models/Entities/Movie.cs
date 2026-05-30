using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Movie : TMDbEntity
    {
        public string Description { get; set; }         // fldDescription (nullable)
        public int Runtime { get; set; }               // fldRuntime
        public string PosterPath { get; set; }        // fldPosterPath
        public string ReleaseDate { get; set; }      // fldReleaseDate
        public long CompanyID { get; set; }         // fldCompanyID (nullable)
        public decimal AverageRating { get; set; } // fldAverageRating (nullable)
        public int RatingCount { get; set; }      // fldRatingCount (nullable)
        public DateTime InsertionDate { get; set; } //fldInsertionDate (nullable) = Current Date


        // Foreign key relationships
        public Company Company { get; set; } // Many-to-one with Role

        // One-to-many relationships
        public List<Rating> Ratings { get; set; } // List of ratings for the movie

        // Many-to-many relationships
        public List<Genre> Genres { get; set; }     // Many-to-many with tblGenres
        public List<Actor> Actors { get; set; }    // Many-to-many with tblActors



        public Movie() : base() { }
        public Movie(int tmdbID, string title, int runtime, string releaseDate, long? companyID = null, string description = "", string posterPath = "../Images/SourceLibrary/defaultMovie.jpg", DateTime? insertionDate = null) : base(tmdbID, title)
        {
            this.Runtime = runtime;
            this.ReleaseDate = releaseDate;
            this.Description = description;
            this.CompanyID = companyID ?? 0;
            this.PosterPath = posterPath;
            this.RatingCount = 0;
            this.InsertionDate = insertionDate == null ? DateTime.Now : (DateTime)insertionDate;

            // Initialize lists
            this.Genres = new List<Genre>();
            this.Actors = new List<Actor>();
            this.Ratings = new List<Rating>();
        }


        public void LinkRatings()
        {
            this.Ratings = RatingsModel.GetRatingListByID(this.TMDbID);
            this.RatingCount = this.Ratings.Count;
        }
        public void LinkGenres()
        {
            this.Genres = GenresModel.GetGenresListByID(this.TMDbID);
        }
        public void LinkActors()
        {
            this.Actors = MoviesModel.GetActorsListByID(this.TMDbID);
        }
        public void SetCompany()
        {
            this.Company = CompaniesModel.GetCompanyByID(CompanyID);
        }
        public void SetCompany(long companyID, string companyName, long RepresentativeID)
        {
            this.Company = new Company(companyName, RepresentativeID, companyID);
        }
        public void AddGenre(Genre genre)
        {
            if (!Genres.Contains(genre))
            {
                Genres.Add(genre);
            }
        }
        public void AddActor(Actor actor)
        {
            if (!Actors.Contains(actor))
            {
                Actors.Add(actor);
            }
        }
        public void AddRating(Rating rating)
        {
            if (!Ratings.Contains(rating))
            {
                Ratings.Add(rating);
                this.RatingCount++;
            }
        }
        public void CalculateAverageRating()
        {
            double averageRating = 0;
            foreach (Rating rating in this.Ratings)
            {
                averageRating += rating.RatingValue;
            }
            if (this.Ratings.Count == 0) this.AverageRating = 0;
            else this.AverageRating = (decimal)averageRating / this.Ratings.Count;
        }
    }
}