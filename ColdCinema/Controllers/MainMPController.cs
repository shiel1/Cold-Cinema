using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class MainMPController
    {
        public static List<int> GetMovieIDsList()
        {
            DataTable dt = MoviesModel.GetMovieIDs();
            List<int> list = new List<int>();
            foreach (DataRow dr in dt.Rows)
                list.Add(int.Parse(dr["fldTMDbID"].ToString()));
            return list;
        }
    }
}