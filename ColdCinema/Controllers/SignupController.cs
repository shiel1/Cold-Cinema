using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class SignupController
    {
        public static bool RegisterUser(string username, string password, string email, string city)
        {
            User user = new User(username, password, email, city: city);
            if (!UsersModel.IsUserExists(username, email, user.UserID))
                return UsersModel.AddUser(user) > 0;
            else return false;
        }

        public static long? GetUserIDBySignature(string email)
        {
            return UsersModel.GetUserIDBySignature(email);
        }
    }
}