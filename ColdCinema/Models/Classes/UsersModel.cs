using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using static System.Collections.Specialized.BitVector32;

namespace ColdCinema.Models.Classes
{
    public static class UsersModel //Change everything to work with user ID and User class
    {
        /// <summary>
        /// Retrieves a user by their UserID.
        /// </summary>
        /// <param name="userID">The userID of the user to retrieve.</param>
        /// <returns>A User object containing the user's data, or null if the user is not found.</returns>
        public static User GetUserByUserID(long userID)
        {
            string query = "SELECT * FROM tblUsers WHERE fldUserID = @UserID";
            var parameters = new Dictionary<string, object> { { "@UserID", userID } };

            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            else
            {
                User user = new User(dr["fldUsername"].ToString(), dr["fldPassword"].ToString(), dr["fldEmail"].ToString(), int.Parse(dr["fldRoleID"].ToString()), DateTime.Parse(dr["fldRegistrationDate"].ToString()), dr["fldCity"].ToString(), userID);
                user.LinkRole(int.Parse(dr["fldRoleID"].ToString()));
                return user;
            }
        }



        /// <summary>
        /// Adds a new user to the database.
        /// </summary>
        /// <param name="user">The user object of the new user.</param>
        /// <returns>The number of rows affected.</returns>
        public static int AddUser(User user)
        {
            string query = "INSERT INTO tblUsers (fldUserID, fldUsername, fldPassword, fldEmail, fldRoleID, fldCity) VALUES (@ID, @Username, @Password, @Email, @RoleID, @City)";
            var parameters = new Dictionary<string, object>
            {
                { "@ID", user.UserID },
                { "@Username", user.Username },
                { "@Password", user.Password },
                { "@Email", user.Email },
                { "@RoleID", user.RoleID },
                { "@City", user.City }
            };
            return MainModel.ExecuteNonQuery(query, parameters);
        }



        /// <summary>
        /// Updates an existing user's details.
        /// </summary>
        /// <param name="username">The username of the user to update.</param>
        /// <param name="password">The new password of the user (optional).</param>
        /// <param name="email">The new email of the user (optional).</param>
        /// <param name="city">The city of the new user.</param>
        /// <returns>The number of rows affected.</returns>
        public static int UpdateUser(long userID, string username = null, string password = null, string email = null, string city = null, int roleID = 2)
        {
            string query = "UPDATE tblUsers SET fldUsername = @Username, fldPassword = @Password, fldEmail = @Email, fldCity = @City, fldRoleID = @RoleID WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", username },
                { "@Password", password },
                { "@Email", email },
                { "@City", city },
                { "@RoleID", roleID },
                { "@ID", userID }
            };
            return MainModel.ExecuteNonQuery(query, parameters);
        }



        /// <summary>
        /// Deletes a user from the database.
        /// </summary>
        /// <param name="username">The username of the user to delete.</param>
        /// <returns>The number of rows affected.</returns>
        public static int DeleteUser(long userID)
        {
            string query = "DELETE FROM tblUsers WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            return MainModel.ExecuteNonQuery(query, parameters);
        }



        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        /// <returns>A DataTable containing all user records.</returns>
        public static DataTable GetAllUsers()
        {
            string query = "SELECT * FROM tblUsers";
            return MainModel.ExecuteMultiRowQuery(query);
        }



        /// <summary>
        /// Checks if a username-email-password combination is valid.
        /// </summary>
        /// <param name="username">The username to check.</param>
        /// <param name="email">The email to check.</param>
        /// <param name="password">The password to check.</param>
        /// <returns>The userID if valid, otherwise null.</returns>
        public static long? CheckCredentials(string username, string email, string password)
        {
            string query = "SELECT * FROM tblUsers WHERE fldUsername = @Username AND fldEmail = @Email AND fldPassword = @Password";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", username },
                { "@Email", email },
                { "@Password", password }
            };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            return long.Parse(dr["fldUserID"].ToString());
        }


        /// <summary>
        /// Checks if a user exists in the database.
        /// </summary>
        /// <param name="email">The email to check.</param>
        /// <returns>True if the user exists, otherwise false.</returns>
        public static bool IsUserExists(string username, string email, long currentUserId)
        {
            string query = "SELECT COUNT(1) FROM tblUsers WHERE fldUsername = @Username AND fldEmail = @Email AND fldUserID != @UserID";
            var parameters = new Dictionary<string, object>
            {
                { "@Username", username },
                { "@Email", email },
                { "@UserID", currentUserId }
            };
            return Convert.ToInt32(MainModel.ExecuteScalar(query, parameters)) > 0;
        }

        public static long? GetUserIDBySignature(string email)
        {
            string query = "SELECT fldUserID FROM tblUsers WHERE fldEmail = @Email";
            var parameters = new Dictionary<string, object> { { "@Email", email } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            return long.Parse(dr["fldUserID"].ToString());
        }

        public static bool ChangeRoleID(long userID, int roleID)
        {
            string query = "UPDATE tblUsers SET fldRoleID = @RoleID WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object>
            {
                { "@RoleID", roleID },
                { "@ID", userID }
            };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}