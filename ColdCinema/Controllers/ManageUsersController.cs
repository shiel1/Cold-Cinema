using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Controllers
{
    public static class ManageUsersController
    {
        public static DataTable GetTblUsers()
        {
            return UsersModel.GetAllUsers();
        }

        public static bool UpdateAccount(long userID, string newUsername, string newPassword, string newEmail, string newSettlement, int newRoleID)
        {
            if (!UsersModel.IsUserExists(newUsername, newEmail, userID))
                return UsersModel.UpdateUser(userID, newUsername, newPassword, newEmail, newSettlement, newRoleID) > 0;
            return false;
        }

        public static bool DeleteAccount(long userID)
        {
            return UsersModel.DeleteUser(userID) > 0;
        }

        public static User GetUserInfo(long userID)
        {
            return UsersModel.GetUserByUserID(userID);
        }
    }
}