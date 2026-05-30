using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class ActorsModel
    {
        public static DataTable GetUserActors(long userID)
        {
            string query = "SELECT fldUserID, fldTMDbID, fldActorName, fldActorProfilePath FROM tblActors INNER JOIN tblUserActors ON tblActors.fldTMDbID = tblUserActors.fldActorID WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);
            return dt;
        }

        public static bool IsActorExists(int actorID)
        {
            string query = "SELECT COUNT(1) FROM tblActors WHERE fldTMDbID = @ActorID;";
            var parameters = new Dictionary<string, object> { { "@ActorID", actorID } };
            return Convert.ToInt32(MainModel.ExecuteScalar(query, parameters)) > 0;
        }

        public static void AddActor(int actorID, string actorName, string actorProfilePath)
        {
            string query = "INSERT INTO tblActors (fldTMDbID, fldActorName, fldActorProfilePath) VALUES (@ActorID, @ActorName, @ActorProfilePath);";
            var parameters = new Dictionary<string, object>
            {
                { "@ActorID", actorID },
                { "@ActorName", actorName },
                { "@ActorProfilePath", actorProfilePath }
            };
            MainModel.ExecuteNonQuery(query, parameters);
        }

        public static bool SaveUserActor(long userID, int actorID)
        {
            string query = "INSERT INTO tblUserActors (fldUserID, fldActorID) VALUES (@ID, @ActorID);";
            var parameters = new Dictionary<string, object> { { "@ID", userID }, { "@ActorID", actorID } };           
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static bool DeleteUserActors(long userID)
        {
            string query = "DELETE FROM tblUserActors WHERE fldUserID = @ID;";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static List<Actor> GetUserActorsAsList(long userID)
        {
            DataTable dt = GetUserActors(userID);
            List<Actor> list = new List<Actor>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new Actor(int.Parse(dr["fldTMDbID"].ToString()), dr["fldActorName"].ToString(), dr["fldActorProfilePath"].ToString()));
            }
            return list;
        }
    }
}