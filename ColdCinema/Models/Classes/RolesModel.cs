using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class RolesModel
    {
        /// <summary>
        /// Retrieves a role by their RoleID.
        /// </summary>
        /// <param name="roleID">The roleID of the role to retrieve.</param>
        /// <returns>A Role object containing the role's data, or null if the role is not found.</returns>
        public static Role GetRoleByRoleID(int roleID)
        {
            string query = "SELECT * FROM tblRoles WHERE fldRoleID = @RoleID";
            var parameters = new Dictionary<string, object> { { "@RoleID", roleID } };

            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;
            else return new Role(roleID, dr["fldName"].ToString(), dr["fldDescription"].ToString());
        }
    }
}