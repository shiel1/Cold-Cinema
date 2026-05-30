using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Actor : TMDbEntity
    {
        public string ActorProfilePath { get; set; } // fldActorProfilePath



        public Actor() : base() { }
        public Actor(int tmdbID, string actorName, string actorProfilePath = "../Images/SourceLibrary/defaultProfile.jpg") : base(tmdbID, actorName)
        {
            this.ActorProfilePath = actorProfilePath;
        }
    }
}