using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class DiscoverController
    {
        private class UserData
        {
            public int PreferredLengthMin { get; set; }
            public int PreferredLengthMax { get; set; }
            public List<Genre> PreferredGenres { get; set; }
            public List<Actor> PreferredActors { get; set; }
            public List<MovieRating> RatedMovies { get; set; }
        }


        public class MovieMatchPercent
        {
            public Movie Movie { get; set; }
            public double MatchPercent { get; set; }
        }


        private class MovieRating
        {
            public MovieRating(Movie movie, int rating)
            {
                Movie = movie;
                Rating = rating;
            }

            public Movie Movie { get; set; }
            public int Rating { get; set; }
        }


        private static class ConstantsValues
        {
            public static class OverallWeightConstants
            {
                public const double GenreWeight = 2.0;
                public const double ActorWeight = 2.5;
                public const double LengthWeight = 1.5;
                public const double OverviewKeywordWeight = 1.0;
                public const double SimilarityBoost = 3.0;
            }

            public static class GenreBasedWeightConstants
            {
                public const double GenreWeight = 3.5;
                public const double ActorWeight = 2.0;
                public const double LengthWeight = 1.0;
                public const double OverviewKeywordWeight = 1.0;
                public const double SimilarityBoost = 2.5;
            }
        }


        public static bool IsInit { get; set; }
        private static UserData UD { get; set; }
        public static List<Movie> AllMovies { get; set; }


        public static bool InitDiscoverSystem(long userID, out (bool, bool, bool) validation)
        {
            UD = GetUserData(userID);
            validation = CheckDataAvailability();
            if (validation.Item3)
            {
                AllMovies = GetAllMovies();
                IsInit = true;
                return true;
            }
            return false;
        }


        /// <summary>
        /// Manages all processes in DiscoverController
        /// </summary>
        /// <param name="userID">The ID of the UD to get his recommendations</param>
        /// <param name="functionType">1 - Recommended | 2 - GenreSpesific | 3 - Rated</param>
        /// <returns>An object depending of the executed processes</returns>
        public static object MainDiscoverManager(int functionType)
        {
            if (!IsInit || functionType < 1 || functionType > 3) return null;

            switch (functionType)
            {
                case 1: return GetRecommendedMovies();
                case 2: return GetGenreSpecificMovies();
                case 3: return GetRatedMovies();
                default: return null;
            }
        }


        // 1 - Suggest movies based on UD data and a list of all movies
        private static List<MovieMatchPercent> GetRecommendedMovies()
        {
            // Exclude movies already rated by the UD
            var ratedMovieIds = new HashSet<int>(UD.RatedMovies.Select(r => r.Movie.TMDbID));
            var candidateMovies = AllMovies.Where(m => !ratedMovieIds.Contains(m.TMDbID)).ToList();

            // Create a dictionary to store movie scores
            Dictionary<Movie, double> movieScores = new Dictionary<Movie, double>();


            // Analyze highly rated movies
            var topRatedMovies = UD.RatedMovies.Where(r => r.Rating >= 8)
                                                 .Select(r => AllMovies
                                                 .FirstOrDefault(m => m.TMDbID == r.Movie.TMDbID))
                                                 .Where(m => m != null)
                                                 .ToList();

            foreach (var movie in candidateMovies)
            {
                double score = 0;

                // Genre matching
                score += ConstantsValues.OverallWeightConstants.GenreWeight * movie.Genres.Count(g => UD.PreferredGenres.Select(i => i.TMDbID).Contains(g.TMDbID));

                // Actor matching
                score += ConstantsValues.OverallWeightConstants.ActorWeight * movie.Actors.Count(a => UD.PreferredActors.Select(i => i.TMDbID).Contains(a.TMDbID));

                // Length preference matching
                if (movie.Runtime >= UD.PreferredLengthMin && movie.Runtime <= UD.PreferredLengthMax)
                {
                    score += ConstantsValues.OverallWeightConstants.LengthWeight;
                }

                // Compare with top-rated movies
                foreach (var topRated in topRatedMovies)
                {
                    // Boost for shared genres
                    score += ConstantsValues.OverallWeightConstants.SimilarityBoost * movie.Genres.Count(g => topRated.Genres.Select(i => i.TMDbID).Contains(g.TMDbID));

                    // Boost for shared actors
                    score += ConstantsValues.OverallWeightConstants.SimilarityBoost * movie.Actors.Count(a => topRated.Actors.Select(i => i.TMDbID).Contains(a.TMDbID));

                    // Boost for similar keywords in the overview
                    score += ConstantsValues.OverallWeightConstants.OverviewKeywordWeight * CountKeywordMatches(movie.Description, topRated.Description);
                }

                // Add to dictionary
                movieScores[movie] = score;
            }


            List<MovieMatchPercent> movieMatchList = movieScores.OrderByDescending(ms => ms.Value)
            .Select(kv => new MovieMatchPercent
            {
                Movie = kv.Key,   // Movie object from dictionary
                MatchPercent = kv.Value // Percent value from dictionary
            })
            .Take(12).ToList();


            return movieMatchList;
        }


        // 2 -  Suggest movies based on top 3 genres
        private static (List<Genre>, List<List<MovieMatchPercent>>) GetGenreSpecificMovies()
        {
            // Step 1: Calculate the top 3 genres
            Dictionary<Genre, int> genreScores = new Dictionary<Genre, int>();

            // Strong bonus for user's selected genres
            foreach (var genre in UD.PreferredGenres)
            {
                genreScores.Add(new Genre(genre.TMDbID, genre.EntityName), UD.RatedMovies.Where(r => r.Rating >= 8).ToList().Count); // Strong bonus
            }

            // Accumulate scores for genres in the user's top-rated movies
            var topRatedMovies = UD.RatedMovies.Where(r => r.Rating >= 8).Select(r => r.Movie);
            foreach (var movie in topRatedMovies)
            {
                foreach (var genre in movie.Genres)
                {
                    if (genreScores.Count(g => g.Key.TMDbID == genre.TMDbID) == 0)
                    {
                        genreScores.Add(new Genre(genre.TMDbID, genre.EntityName), 1);
                    }
                    else
                    {
                        foreach (var keyValuePair in genreScores.ToList())
                        {
                            Genre keyGenre = keyValuePair.Key;
                            if (keyGenre.TMDbID == genre.TMDbID)
                                genreScores[keyGenre] = genreScores[keyGenre] + 1;
                        }
                    }
                }
            }

            // Get the top 3 genres based on scores
            var topGenres = genreScores.OrderByDescending(g => g.Value).Take(3).Select(g => g.Key).ToList();

            // Step 2: Create recommendation lists for each genre
            List<List<MovieMatchPercent>> genreRecommendations = new List<List<MovieMatchPercent>>();
            List<Movie> previousMovies = new List<Movie>(); // To keep track of movies from the previous iteration
            int count = 0;

            foreach (var genre in topGenres)
            {
                Dictionary<Movie, double> movieScores = new Dictionary<Movie, double>();

                // Candidate movies that belong to the current genre
                var candidateMovies = AllMovies.Where(m => m.Genres.Any(g => g.TMDbID == genre.TMDbID) && !UD.RatedMovies.Any(um => um.Movie.TMDbID == m.TMDbID)).ToList();
                //Genres[0].TMDbID == genre.TMDbID

                // Analyze each candidate movie
                foreach (var movie in candidateMovies)
                {
                    double score = 0;

                    // Genre matching (extra focus on the current genre)
                    score += ConstantsValues.GenreBasedWeightConstants.GenreWeight * movie.Genres.Count(g => g.TMDbID == genre.TMDbID);

                    // Actor matching
                    score += ConstantsValues.GenreBasedWeightConstants.ActorWeight * movie.Actors.Count(a => UD.PreferredActors.Select(i => i.TMDbID).Contains(a.TMDbID));

                    // Length preference matching
                    if (movie.Runtime >= UD.PreferredLengthMin && movie.Runtime <= UD.PreferredLengthMax)
                    {
                        score += ConstantsValues.GenreBasedWeightConstants.LengthWeight;
                    }

                    // Compare with top-rated movies
                    foreach (var topRated in topRatedMovies)
                    {
                        // Boost for shared genres (with current genre emphasized)
                        score += ConstantsValues.GenreBasedWeightConstants.SimilarityBoost * movie.Genres.Count(g => g.TMDbID == genre.TMDbID);

                        // Boost for shared actors
                        score += ConstantsValues.GenreBasedWeightConstants.SimilarityBoost * movie.Actors.Count(a => topRated.Actors.Select(i => i.TMDbID).Contains(a.TMDbID));

                        // Boost for similar keywords in the overview
                        score += ConstantsValues.GenreBasedWeightConstants.OverviewKeywordWeight * CountKeywordMatches(movie.Description, topRated.Description);
                    }

                    movieScores[movie] = score;
                }

                // Sort and select top 10 movies for the current genre
                var topMoviesForGenre = movieScores.OrderByDescending(ms => ms.Value)
                    .Select(kv => new MovieMatchPercent
                    {
                        Movie = kv.Key,
                        MatchPercent = kv.Value
                    })
                    .Skip(count * 0)
                    .Take(10)
                    .ToList();

                count++;

                if (previousMovies.Any()) // If this isn't the first iteration
                {
                    // Find the overlap (movies that are in both previous and current list)
                    var overlap = topMoviesForGenre.Where(m => previousMovies.Select(p => p.TMDbID).Contains(m.Movie.TMDbID)).ToList();

                    // If more than 30% overlap, adjust the current list
                    int maxOverlapCount = (int)(topMoviesForGenre.Count * 0.3);
                    if (overlap.Count > maxOverlapCount)
                    {
                        // Remove movies that are overlapping (to respect the 30% rule)
                        topMoviesForGenre = topMoviesForGenre.Where(m => !previousMovies.Select(p => p.TMDbID).Contains(m.Movie.TMDbID)).ToList();

                        // Add new movies that were not part of the overlap to complete the list
                        var additionalMovies = candidateMovies.Where(m => !topMoviesForGenre.Select(t => t.Movie.TMDbID).Contains(m.TMDbID))
                                                               .Take(10 - topMoviesForGenre.Count).ToList();

                        topMoviesForGenre.AddRange(additionalMovies.Select(m => new MovieMatchPercent
                        {
                            Movie = m,
                            MatchPercent = movieScores[m]
                        }));
                    }
                }


                genreRecommendations.Add(topMoviesForGenre);

                previousMovies = topMoviesForGenre.Select(m => m.Movie).ToList();
            }

            // Step 3: Return the lists
            return (topGenres, genreRecommendations);
        }


        //  3 - Return top rated movies by the user
        private static List<MovieRating> GetRatedMovies()
        {
            return UD.RatedMovies.Where(r => r.Rating >= 8).OrderByDescending(m => m.Rating).Take(20).ToList();
        }


        // Helper method to count keyword matches between two strings
        private static int CountKeywordMatches(string text1, string text2)
        {
            if (string.IsNullOrWhiteSpace(text1) || string.IsNullOrWhiteSpace(text2))
                return 0;

            var words1 = Regex.Replace(text1, @"[^\w\s]", "").Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Where(word => word.Length > 3).ToArray().Select(w => w.ToLower()).ToHashSet();

            var words2 = Regex.Replace(text2, @"[^\w\s]", "").Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Where(word => word.Length > 3).ToArray().Select(w => w.ToLower()).ToHashSet();

            return words1.Intersect(words2).Count();
        }


        private static UserData GetUserData(long userID)
        {
            User user = UsersModel.GetUserByUserID(userID);
            user.LinkDuration();
            user.LinkGenres();
            user.LinkActors();
            user.LinkRating();

            List<MovieRating> movieList = new List<MovieRating>();
            foreach (Rating r in user.Ratings)
            {
                r.LinkMovie(r.MovieID);

                r.Movie.LinkGenres();
                r.Movie.LinkActors();
                r.Movie.LinkRatings();
                r.Movie.CalculateAverageRating();
                movieList.Add(new MovieRating(r.Movie, r.RatingValue));
            }

            UserData userData = new UserData()
            {
                PreferredLengthMin = user.PreferredDuration.LowerBorder,
                PreferredLengthMax = user.PreferredDuration.UpperBorder,
                PreferredGenres = user.SelectedGenres,
                PreferredActors = user.SelectedActors,
                RatedMovies = movieList
            };

            return userData;
        }


        private static List<Movie> GetAllMovies()
        {
            DataTable dt = MoviesModel.GetAllMovies();
            List<Movie> allMovies = new List<Movie>();
            foreach (DataRow dr in dt.Rows)
            {
                Movie movie = new Movie(
                    int.Parse(dr["fldTMDbID"].ToString()),
                    dr["fldTitle"].ToString(),
                    int.Parse(dr["fldRuntime"].ToString()),
                    dr["fldReleaseDate"].ToString(),
                    long.Parse(dr["fldCompanyID"].ToString()),
                    dr["fldDescription"].ToString(),
                    dr["fldPosterPath"].ToString(),
                    DateTime.Parse(dr["fldInsertionDate"].ToString()));

                movie.LinkGenres();
                movie.LinkActors();
                movie.LinkRatings();
                movie.CalculateAverageRating();

                allMovies.Add(movie);
            }
            return allMovies;
        }


        private static (bool, bool, bool) CheckDataAvailability()
        {
            (bool, bool, bool) flags;
            if (UD.PreferredGenres.Count < 3 || UD.PreferredActors.Count < 3)
                flags.Item1 = false;
            else flags.Item1 = true;

            if (UD.RatedMovies.Count < 3)
                flags.Item2 = false;
            else flags.Item2 = true;

            if (UD.PreferredGenres.Count + UD.PreferredActors.Count + UD.RatedMovies.Count >= 10)
                flags.Item3 = true;
            else flags.Item3 = flags.Item1 && flags.Item2;

            return flags;
        }
    }
}