using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace ColdCinema.Controllers
{
    public class PaymentProcessor
    {
        public static string GetCardType(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber))
                return "Unknown";

            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            if (cardNumber.StartsWith("4"))
                return "Visa";
            else if (cardNumber.StartsWith("34") || cardNumber.StartsWith("37"))
                return "American Express";
            else if (Regex.IsMatch(cardNumber, @"^5[1-5]") ||
                     Regex.IsMatch(cardNumber, @"^2(2[2-9][1-9]|[3-6][0-9]{2}|7[01][0-9]|720)"))
                return "Mastercard";
            else if (Regex.IsMatch(cardNumber, @"^6011|^65|^64[4-9]|^622(12[6-9]|1[3-9][0-9]|[2-8][0-9]{2}|9([01][0-9]|2[0-5]))"))
                return "Discover";
            else if (Regex.IsMatch(cardNumber, @"^3(0[0-5]|[68])"))
                return "Diners Club";
            else if (Regex.IsMatch(cardNumber, @"^35(2[89]|[3-8][0-9])"))
                return "JCB";

            return "Unknown";
        }

        public class PaymentResult
        {
            public bool Success { get; set; }
            public string Message { get; set; }
            public string TransactionID { get; set; }
        }

        public PaymentResult ProcessPayment(PaymentMethod method, decimal amount, bool useRandom = true)
        {
            // Simulate card validation rules
            if (string.IsNullOrWhiteSpace(method.CardNumber) || method.CardNumber.Length < 12)
            {
                return new PaymentResult
                {
                    Success = false,
                    Message = "Invalid card number."
                };
            }

            if (method.ExpiryYear < DateTime.Now.Year % 100 ||
                (method.ExpiryYear == DateTime.Now.Year && method.ExpiryMonth < DateTime.Now.Month))
            {
                return new PaymentResult
                {
                    Success = false,
                    Message = "Card has expired."
                };
            }

            // Simulate random outcome for testing
            bool isApproved = !useRandom || amount <= 600 || new Random().Next(1, 101) <= 80; // 70% success rate
            return new PaymentResult
            {
                Success = isApproved,
                Message = isApproved ? "Transaction approved" : "Transaction declined",
                TransactionID = Guid.NewGuid().ToString()
            };
        }
    }

}