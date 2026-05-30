using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class Request
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime OpenDate { get; set; }
        public string Status { get; set; }
        public List<Message> Messages { get; set; }
    }
}