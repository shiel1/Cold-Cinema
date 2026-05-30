using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Role
    {
        public long RoleID { get; set; }          // fldRoleID
        public string Name { get; set; }         // fldRoleName
        public string Description { get; set; } // fldRoleDescription (nullable)



        public Role() { }
        public Role(int roleID, string name, string description)
        {
            this.RoleID = roleID;
            this.Name = name;
            this.Description = description;
        }
    }
}