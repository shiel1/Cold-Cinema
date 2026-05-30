using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class SeatType
    {
        public long TypeID { get; set; }          // fldTypeID
        public string Name { get; set; }         // fldName
        public string Description { get; set; } // fldDescription (nullable)


        public SeatType() { }
        public SeatType(int typeID, string name, string description)
        {
            this.TypeID = typeID;
            this.Name = name;
            this.Description = description;
        }
    }
}