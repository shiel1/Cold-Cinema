using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class TMDbEntity
    {
        public int TMDbID { get; set; }
        public string EntityName { get; set; }



        public TMDbEntity() { }
        public TMDbEntity(int TMDbID, string EntityName)
        {
            this.TMDbID = TMDbID;
            this.EntityName = EntityName;
        }
    }
}