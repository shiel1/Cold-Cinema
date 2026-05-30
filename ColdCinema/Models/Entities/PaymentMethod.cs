using ColdCinema.Models.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColdCinema.Models.Entities
{
    public class PaymentMethod
    {
        public long MethodID { get; set; }               // fldMethodID
        public long UserID { get; set; }                // fldUserID
        public string CardNumber { get; set; }         // fldCardNumber
        public string CardType { get; set; }          // fldCardType
        public int ExpiryMonth { get; set; }         //fldExpiryMonth
        public int ExpiryYear { get; set; }         //fldExpiryYear
        public string CardHolderName { get; set; } // fldCardHolderName

        // Foreign key relationships
        public User User { get; set; } // Many-to-one with User (unused)


        public PaymentMethod() { }
        public PaymentMethod(long userID, string cardNumber, string cardType, int expiryMonth, int expiryYear, string cardHolderName, long? methodID = null)
        {
            if (methodID == null) this.MethodID = Models.Classes.MainModel.GetRandomID("tblPaymentMethods", "fldMethodID");
            else this.MethodID = (long)methodID;

            UserID = userID;
            CardNumber = cardNumber;
            CardType = cardType;
            ExpiryMonth = expiryMonth;
            ExpiryYear = expiryYear;
            CardHolderName = cardHolderName;
        }



        public void LinkUser()
        {
            this.User = UsersModel.GetUserByUserID(this.UserID);
        }
    }
}