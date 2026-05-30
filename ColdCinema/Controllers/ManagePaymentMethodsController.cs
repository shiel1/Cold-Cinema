using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static QRCoder.PayloadGenerator.ShadowSocksConfig;

namespace ColdCinema.Controllers
{
    public static class ManagePaymentMethodsController
    {
        public static List<PaymentMethod> GetPaymentMethodsByUserID(long userID)
        {
            return PaymentMethodsModel.GetPaymentMethodsByUserID(userID);
        }

        public static bool DeleteMethod(long methodID)
        {
            return PaymentMethodsModel.DeleteMethod(methodID);
        }

        public static void InsertMethod(PaymentMethod method)
        {
            PaymentMethodsModel.InsertMethod(method);
        }

    }
}