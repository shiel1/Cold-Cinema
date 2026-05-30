using PromotersPortalApp.Models;
using PromotersPortalApp.PromotersPortalReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PromotersPortalApp.Controllers
{
    public static class LoginController
    {
        public static long? PromoterLogin(string username, string email, string password)
        {
            return MainPromotersModel.PromoterLogin(username, email, password);
        }

        public static Company GetCompanyByUserId(long userID)
        {
            return MainPromotersModel.GetCompanyByUserId(userID);
        }
    }
}