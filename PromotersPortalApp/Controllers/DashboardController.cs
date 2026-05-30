using PromotersPortalApp.Models;
using PromotersPortalApp.PromotersPortalReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PromotersPortalApp.Controllers
{
    public static class DashboardController
    {
        // Use of Tuple
        public static (int, decimal, int, List<Movie>, int) GetStatistics(long companyID)
        {
            List<Movie> movies = MainPromotersModel.GetMoviesByCompanyID(companyID).ToList();

            int count = movies.Count;

            decimal averageRating = GetAverageRatingByCompany(companyID);

            int placement = CalculatePlacement(companyID, out int CompaniesCount);

            List<Movie> top5Movies = movies.Where(m => m.AverageRating > 0).OrderByDescending(m => m.AverageRating).Take(5).ToList();

            return (count, averageRating, placement, top5Movies, CompaniesCount);
        }

        private static decimal GetAverageRatingByCompany(long companyID)
        {
            List<Movie> movies = MainPromotersModel.GetMoviesByCompanyID(companyID).ToList();
            if (movies.Where(m => m.AverageRating > 0).ToList().Count == 0) return 0;
            return movies.Where(m => m.AverageRating > 0).Average(m => m.AverageRating);
        }

        private static int CalculatePlacement(long currentCompanyID, out int totalCompanies)
        {
            // Get an array with all company IDs
            long[] companyIDs = MainPromotersModel.GetCompanyIDs();

            totalCompanies = companyIDs.Length;

            // Get a dictionary with company IDs and average ratings
            Dictionary<long, decimal> companyRatings = companyIDs.ToDictionary(companyID => companyID, companyID => GetAverageRatingByCompany(companyID));

            // Sort the dictionary by the average rating in descending order and convert to a list of KeyValuePair
            List<KeyValuePair<long, decimal>> sortedCompanyRatings = companyRatings.OrderByDescending(entry => entry.Value).ToList();

            // Find the position of the current company in the sorted list
            int position = sortedCompanyRatings.FindIndex(entry => entry.Key == currentCompanyID) + 1;
            
            return position;
        }
    }
}