using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Classes
{
    public static class PaymentMethodsModel
    {
        public static List<PaymentMethod> GetPaymentMethodsByUserID(long userID)
        {
            string query = "SELECT * FROM tblPaymentMethods WHERE fldUserID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", userID } };
            DataTable dt = MainModel.ExecuteMultiRowQuery(query, parameters);

            List<PaymentMethod> methods = new List<PaymentMethod>();

            foreach (DataRow dr in dt.Rows)
            {
                PaymentMethod method = new PaymentMethod
                {
                    MethodID = Convert.ToInt64(dr["fldMethodID"]),
                    UserID = Convert.ToInt64(dr["fldUserID"]),
                    CardNumber = dr["fldCardNumber"].ToString(),
                    CardType = dr["fldCardType"].ToString(),
                    ExpiryMonth = Convert.ToInt32(dr["fldExpiryMonth"]),
                    ExpiryYear = Convert.ToInt32(dr["fldExpiryYear"]),
                    CardHolderName = dr["fldCardHolderName"].ToString()
                };
                methods.Add(method);
            }

            return methods;
        }

        public static bool PaymentMethodIsExist(long methodID)
        {
            string query = "SELECT * FROM tblPaymentMethods WHERE fldMethodID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", methodID } };
            return MainModel.ExecuteSingleRowQuery(query, parameters) != null;
        }

        public static PaymentMethod GetPaymentMethodByID(long methodID)
        {
            string query = "SELECT * FROM tblPaymentMethods WHERE fldMethodID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", methodID } };
            DataRow dr = MainModel.ExecuteSingleRowQuery(query, parameters);
            if (dr == null) return null;

            PaymentMethod method = new PaymentMethod
            {
                MethodID = Convert.ToInt64(dr["fldMethodID"]),
                UserID = Convert.ToInt64(dr["fldUserID"]),
                CardNumber = dr["fldCardNumber"].ToString(),
                CardType = dr["fldCardType"].ToString(),
                ExpiryMonth = Convert.ToInt32(dr["fldExpiryMonth"]),
                ExpiryYear = Convert.ToInt32(dr["fldExpiryYear"]),
                CardHolderName = dr["fldCardHolderName"].ToString()
            };

            return method;
        }

        public static bool DeleteMethod(long methodID)
        {
            string query = "DELETE FROM tblPaymentMethods WHERE fldMethodID = @ID";
            var parameters = new Dictionary<string, object> { { "@ID", methodID } };
            return MainModel.ExecuteNonQuery(query, parameters) > 0;
        }

        public static void InsertMethod(PaymentMethod method)
        {
            string query = "INSERT INTO tblPaymentMethods (fldMethodID, fldUserID, fldCardNumber, fldCardType, fldExpiryMonth, fldExpiryYear, fldCardHolderName) VALUES (@MethodID, @UserID, @CardNumber, @CardType, @ExpiryMonth, @ExpiryYear, @CardHolderName)";
            var parameters = new Dictionary<string, object>
            {
                { "@MethodID", method.MethodID },
                { "@UserID", method.UserID },
                { "@CardNumber", method.CardNumber },
                { "@CardType", method.CardType },
                { "@ExpiryMonth", method.ExpiryMonth },
                { "@ExpiryYear", method.ExpiryYear },
                { "@CardHolderName", method.CardHolderName }
            };
            MainModel.ExecuteNonQuery(query, parameters);
        }
    }
}