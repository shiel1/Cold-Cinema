using PromotersPortalApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PromotersPortalApp.Controllers
{
    public static class CompanyManagmentController
    {
        public static bool UpdateCompanyName(long companyID, string companyName)
        {
            return MainPromotersModel.UpdateCompanyName(companyID, companyName);
        }
    }
}