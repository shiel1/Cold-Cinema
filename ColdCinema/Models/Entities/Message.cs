using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Message
    {
        public string Author { get; set; }
        public DateTime Timestamp { get; set; }
        public string Content { get; set; }
        
    }
}