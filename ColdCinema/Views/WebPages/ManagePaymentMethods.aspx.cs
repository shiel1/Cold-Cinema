using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static QRCoder.PayloadGenerator.ShadowSocksConfig;

namespace ColdCinema.Views.WebPages
{
    public partial class ManagePaymentMethods : System.Web.UI.Page
    {
        public long _userID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null) Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in
            _userID = long.Parse(Session["UserID"].ToString());

            if (!IsPostBack)
                BindMethodsRepeater();
        }

        private void BindMethodsRepeater()
        {
            ExisitingMethodsRepeater.DataSource = ManagePaymentMethodsController.GetPaymentMethodsByUserID(_userID);
            ExisitingMethodsRepeater.DataBind();
        }

        protected void BtnAddPaymentMethod_Click(object sender, EventArgs e)
        {
            string[] monthYear = Request.Form["ExpirationDate"].Split('/');
            if (monthYear == null || monthYear.Length != 2)
            {
                insertFail.Text = "Invalid Expiration Date";
                insertFail.Visible = true;
                return;
            }

            PaymentMethod method = new PaymentMethod(_userID, Request.Form["CardNumber"],
                PaymentProcessor.GetCardType(Request.Form["CardNumber"]),
                int.Parse(monthYear[0]), int.Parse(monthYear[1]),
                Request.Form["HolderName"]);

            PaymentProcessor pp = new PaymentProcessor();

            var result = pp.ProcessPayment(method, 0, false);

            if (result.Success)
            {
                ManagePaymentMethodsController.InsertMethod(method);
                insertSuccess.Text = "Successfully inserted new method!";
                insertFail.Visible = true;
                BindMethodsRepeater();
            }
            else
            {
                insertFail.Text = "Unable to insert payment method - " + result.Message;
                insertFail.Visible = true;
            }
        }

        protected void BtnDeleteMethod_Command(object sender, CommandEventArgs e)
        {
            long methodID = long.Parse(e.CommandArgument.ToString());
            if (ManagePaymentMethodsController.DeleteMethod(methodID))
            {
                deleteSuccess.Text = "Successfully deleted method : " + methodID;
                deleteSuccess.Visible = true;
                BindMethodsRepeater();
            }
            else
            {
                deleteFail.Text = "Failed to delete method!";
                deleteFail.Visible = true;
            }
        }
    }
}