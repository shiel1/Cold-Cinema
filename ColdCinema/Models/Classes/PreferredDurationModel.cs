using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class PreferredDurationModel
    {
        public static PreferredDuration GetPreferredDuration(long userID)
        {
            string query = "SELECT * FROM tblPreferredDuration WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            return new PreferredDuration(userID, int.Parse(dr["fldLowerBorder"].ToString()), int.Parse(dr["fldUpperBorder"].ToString()));
        }

        public static bool SavePreferredDuration(long userID, int minTime, int maxTime)
        {
            string delQuery = "DELETE FROM tblPreferredDuration WHERE fldUserID = @ID";
            var delParams = new Dictionary<string, object> { { "@ID", userID } };
            MainModel.ExecuteNonQuery(delQuery, delParams);

            string insQuery = "INSERT INTO tblPreferredDuration (fldUserID, fldLowerBorder, fldUpperBorder) VALUES (@ID, @MinDuration, @MaxDuration)";
            var insParams = new Dictionary<string, object>
            {
                { "@ID", userID },
                { "@MinDuration", minTime },
                { "@MaxDuration", maxTime }
            };

            return MainModel.ExecuteNonQuery(insQuery, insParams) > 0;
        }
    }
}