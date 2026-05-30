using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class EditPreferencesController
    {
        public static PreferredDuration GetDurationPreferences(long userID)
        {
            return PreferredDurationModel.GetPreferredDuration(userID);
        }

        public static List<Genre> GetGenres()
        {
            DataTable genresTable = GenresModel.GetGenres();
            List<Genre> genres = new List<Genre>();

            foreach (DataRow dr in genresTable.Rows)
                genres.Add(new Genre(int.Parse(dr["fldTMDbID"].ToString()), dr["fldGenreName"].ToString()));

            return genres;
        }


        // Using Polymorphism to append different objects to a list of the parent type
        public static List<TMDbEntity> GetUserTMDbSelection(long userID)
        {
            DataTable userGenresTable = GenresModel.GetUserGenres(userID);
            DataTable userActorsTable = ActorsModel.GetUserActors(userID);

            List<TMDbEntity> userSelections = new List<TMDbEntity>();
            if (userGenresTable == null && userActorsTable == null) return userSelections;


            DataRowCollection genresRows = userGenresTable.Rows, actorsRows = userActorsTable.Rows;

            for (int i = 0; i < genresRows.Count || i < actorsRows.Count; i++)
            {
                if (i < genresRows.Count)
                    userSelections.Add(new Genre(int.Parse(genresRows[i]["fldTMDbID"].ToString()), genresRows[i]["fldGenreName"].ToString()));
                
                if (i < actorsRows.Count)
                    userSelections.Add(new Actor(int.Parse(actorsRows[i]["fldTMDbID"].ToString()), actorsRows[i]["fldActorName"].ToString(), actorsRows[i]["fldActorProfilePath"].ToString()));
            }

            return userSelections;
        }


        public static bool SavePreferredDuration(long userID, int minMinutes, int maxMinutes)
        {
            return PreferredDurationModel.SavePreferredDuration(userID, minMinutes, maxMinutes);
        }

        public static bool SavePreferredGenres(long userID, List<int> userSelectedGenres)
        {
            GenresModel.DeleteUserGenres(userID);

            bool isSuccessful = true;
            for (int i = 0; i < userSelectedGenres.Count; i++)
                if (!GenresModel.SaveUserGenre(userID, userSelectedGenres[i]))
                    isSuccessful = false;

            return isSuccessful;
        }

        public static bool IsActorExists(int actorID)
        {
            return ActorsModel.IsActorExists(actorID);
        }

        public static void AddActor(int actorID, string actorName, string actorProfilePath)
        {
            ActorsModel.AddActor(actorID, actorName, actorProfilePath);
        }

        public static bool SaveUserActors(long userID, List<int> userSelectedActors)
        {
            ActorsModel.DeleteUserActors(userID);
            bool isSuccessful = true;
            for (int i = 0; i < userSelectedActors.Count; i++)
                if (!ActorsModel.SaveUserActor(userID, userSelectedActors[i]))
                    isSuccessful = false;
            return isSuccessful;
        }
    }
}