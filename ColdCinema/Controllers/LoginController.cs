using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class LoginController
    {
        public static long? LogInRequest(string username, string email, string password)
        {
            return UsersModel.CheckCredentials(username, email, password);
        }

        public static User GetUserInfo(long userID)
        {
            return UsersModel.GetUserByUserID(userID);
        }
    }
}