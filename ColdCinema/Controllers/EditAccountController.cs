using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class EditAccountController
    {
        public static bool UpdateAccount(long userID, string newUsername, string newPassword, string newEmail, string newSettlement, int exisitingRoleID)
        {
            if (!UsersModel.IsUserExists(newUsername, newEmail, userID))
                return UsersModel.UpdateUser(userID, newUsername, newPassword, newEmail, newSettlement, exisitingRoleID) > 0;
            return false;
        }

        public static User GetUserInfo(long userID)
        {
            return UsersModel.GetUserByUserID(userID);
        }

        public static bool DeleteAccount(long userID)
        {
            return UsersModel.DeleteUser(userID) > 0;
        }
    }
}