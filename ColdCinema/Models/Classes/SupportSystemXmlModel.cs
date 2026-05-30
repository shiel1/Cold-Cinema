using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using System.IO;
using ColdCinema.Models.Entities;

namespace ColdCinema.Models.Classes
{
    public class SupportSystemXmlModel
    {
        private readonly string XmlFilePath;

        /// <summary>
        /// Ensures the XML file exists and initializes it if missing.
        /// </summary>
        public SupportSystemXmlModel()
        {
            XmlFilePath = HttpContext.Current.Server.MapPath("~/App_Data/SupportSystem.xml");

            if (!File.Exists(XmlFilePath))
            {
                var doc = new XDocument(new XElement("SupportRequests"));
                doc.Save(XmlFilePath);
            }
        }

        
        /// <summary>
        /// Adds a new support request by a user.
        /// </summary>
        /// <param name="userID">The ID of the user creating the request.</param>
        /// <param name="title">The title of the request.</param>
        /// <param name="message">The initial message from the user.</param>
        /// <returns>True if the request has been added. False otherwise.</returns>
        public bool AddRequest(long userID, string username, string title, string message)
        {
            var doc = XDocument.Load(XmlFilePath);

            var request = new XElement("Request",
                new XAttribute("Id", Guid.NewGuid().ToString()),
                new XAttribute("UserId", userID),
                new XAttribute("Title", title),
                new XAttribute("Author", username),
                new XAttribute("OpenDate", DateTime.UtcNow.ToString("o")),
                new XAttribute("Status", "Open"),
                new XElement("Messages",
                    new XElement("Message",
                        new XAttribute("Author", "OP"),
                        new XAttribute("Timestamp", DateTime.UtcNow.ToString("o")),
                        message
                    )
                )
            );

            try
            {
                doc.Root.Add(request);
                doc.Save(XmlFilePath);
                return true;
            }
            catch { return false; }
        }


        /// <summary>
        /// Adds a reply from the staff team to an existing request.
        /// </summary>
        /// <param name="requestId">The ID of the request to reply to.</param>
        /// <param name="reply">The reply message from the staff.</param>
        /// <returns>True if the reply has been added. False otherwise.</returns>
        public bool AddReply(string requestId, string reply, bool isStaff = false)
        {
            var doc = XDocument.Load(XmlFilePath);

            var request = doc.Root.Elements("Request")
                .FirstOrDefault(r => r.Attribute("Id")?.Value == requestId && r.Attribute("Status")?.Value == "Open");

            if (request != null)
            {
                var messages = request.Element("Messages");
                messages.Add(new XElement("Message",
                    new XAttribute("Author", isStaff? "staff": request.Attribute("Author").Value),
                    new XAttribute("Timestamp", DateTime.UtcNow.ToString("o")),
                    reply
                ));
                doc.Save(XmlFilePath);

                return true;
            }
            return false;
        }


        /// <summary>
        /// Marks a request as closed.
        /// </summary>
        /// <param name="requestId">The ID of the request to close.</param>
        /// <returns>True if the request has been closed. False otherwise.</returns>
        public bool CloseRequest(string requestId)
        {
            var doc = XDocument.Load(XmlFilePath);

            var request = doc.Root.Elements("Request")
                .FirstOrDefault(r => r.Attribute("Id")?.Value == requestId);

            if (request != null)
            {
                request.SetAttributeValue("Status", "Closed");
                doc.Save(XmlFilePath);

                return true;
            }
            return false;
        }


        /// <summary>
        /// Marks a request as open.
        /// </summary>
        /// <param name="requestId">The ID of the request to open.</param>
        /// <returns>True if the request has been opened. False otherwise.</returns>
        public bool OpenRequest(string requestId)
        {
            var doc = XDocument.Load(XmlFilePath);

            var request = doc.Root.Elements("Request")
                .FirstOrDefault(r => r.Attribute("Id")?.Value == requestId);

            if (request != null)
            {
                request.SetAttributeValue("Status", "Open");
                doc.Save(XmlFilePath);

                return true;
            }
            return false;
        }


        public bool DeleteRequest(string requestId)
        {
            var doc = XDocument.Load(XmlFilePath);

            var request = doc.Root.Elements("Request")
                .FirstOrDefault(r => r.Attribute("Id")?.Value == requestId);

            if (request != null)
            {
                request.Remove();
                doc.Save(XmlFilePath);
                return true;
            }
            return false;
        }


        /// <summary>
        /// Retrieves all open requests for a specific user.
        /// </summary>
        /// <param name="userID">The user ID to filter requests by.</param>
        /// <returns>A list of open requests for the user.</returns>
        public List<Request> GetRequestsByUser(long userID)
        {
            var doc = XDocument.Load(XmlFilePath);

            var requests = doc.Root.Elements("Request")
                .Where(r => r.Attribute("UserId")?.Value == userID.ToString())
                .Select(r => new Request
                {
                    Id = r.Attribute("Id")?.Value,
                    UserId = r.Attribute("UserId")?.Value,
                    Title = r.Attribute("Title")?.Value,
                    Author = r.Attribute("Author")?.Value,
                    OpenDate = DateTime.Parse(r.Attribute("OpenDate")?.Value),
                    Status = r.Attribute("Status")?.Value,
                    Messages = r.Element("Messages")?.Elements("Message").Select(m => new Message
                    {
                        Author = m.Attribute("Author")?.Value,
                        Timestamp = DateTime.Parse(m.Attribute("Timestamp")?.Value),
                        Content = m.Value
                    }).ToList()
                }).ToList();

            return requests;
        }


        /// <summary>
        /// Retrieves all requests across all users.
        /// </summary>
        /// <returns>A list of all requests.</returns>
        public List<Request> GetAllRequests()
        {
            var doc = XDocument.Load(XmlFilePath);

            var requests = doc.Root.Elements("Request")
                //.Where(r => r.Attribute("Status")?.Value == "Open")
                .Select(r => new Request
                {
                    Id = r.Attribute("Id")?.Value,
                    UserId = r.Attribute("UserId")?.Value,
                    Title = r.Attribute("Title")?.Value,
                    Author = r.Attribute("Author")?.Value,
                    OpenDate = DateTime.Parse(r.Attribute("OpenDate")?.Value),
                    Status = r.Attribute("Status")?.Value,
                    Messages = r.Element("Messages")?.Elements("Message").Select(m => new Message
                    {
                        Author = m.Attribute("Author")?.Value,
                        Timestamp = DateTime.Parse(m.Attribute("Timestamp")?.Value),
                        Content = m.Value
                    }).ToList()
                }).ToList();

            return requests;
        }


        /// <summary>
        /// Retrieves the entire chat history for a specific request.
        /// </summary>
        /// <param name="requestId">The ID of the request to retrieve.</param>
        /// <returns>The chat history as a list of messages.</returns>
        public List<Message> GetChatHistory(string requestId)
        {
            var doc = XDocument.Load(XmlFilePath);

            var request = doc.Root.Elements("Request")
                .FirstOrDefault(r => r.Attribute("Id")?.Value == requestId);

            if (request == null)
                return new List<Message>();

            var messages = request.Element("Messages")?.Elements("Message")
                .Select(m => new Message
                {
                    Author = m.Attribute("Author")?.Value,
                    Timestamp = DateTime.Parse(m.Attribute("Timestamp")?.Value),
                    Content = m.Value
                }).ToList();

            return messages ?? new List<Message>();
        }
    }

}