using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace ColdCinema.Controllers
{
    public static class SupportRequestsController
    {
        public static SupportSystemXmlModel CreateInstance()
        {
            return new SupportSystemXmlModel();
        }


        public static bool AddRequest(SupportSystemXmlModel instance, long userID, string username, string title, string message)
        {
            return instance.AddRequest(userID, username, title, message);
        }

        
        public static bool AddReply(SupportSystemXmlModel instance, string requestId, string reply, bool isStaff = false)
        {
            return instance.AddReply(requestId, reply, isStaff);
        }

        
        public static bool CloseRequest(SupportSystemXmlModel instance, string requestId)
        {
            return instance.CloseRequest(requestId);
        }

        public static bool OpenRequest(SupportSystemXmlModel instance, string requestId)
        {
            return instance.OpenRequest(requestId);
        }


        public static List<Request> GetRequestsByUser(SupportSystemXmlModel instance, long userID)
        {
            return instance.GetRequestsByUser(userID);
        }


        public static List<Request> GetAllRequests(SupportSystemXmlModel instance)
        {
            return instance.GetAllRequests();
        }

        
        public static List<Message> GetChatHistory(SupportSystemXmlModel instance, string requestId)
        {
            return instance.GetChatHistory(requestId);
        }


        public static bool DeleteRequest(SupportSystemXmlModel instance, string requestId)
        {
            return instance.DeleteRequest(requestId);
        }
    }
}