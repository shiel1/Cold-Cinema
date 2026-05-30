using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Genre : TMDbEntity
    {
        public Genre() : base() { }
        public Genre(int tmdbID, string genreName) : base(tmdbID, genreName) { }
    }
}