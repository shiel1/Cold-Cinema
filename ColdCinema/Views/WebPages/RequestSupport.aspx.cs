using ColdCinema.Controllers;
using ColdCinema.Models.Classes;
using System;
using System.Web;

namespace ColdCinema.Views.WebPages
{
    public partial class RequestSupport : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in
            }

            if (!IsPostBack)
            {
                CheckUrlRedirect();
            }
        }

        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            long userID = long.Parse(Session["UserID"].ToString());

            SupportSystemXmlModel sXml = SupportRequestsController.CreateInstance();

            string title = TitleTextBox.Text, content = ContentTextBox.Text;

            if (SupportRequestsController.AddRequest(sXml, userID, Session["Username"].ToString(), title, content))
            {
                successMessage.Text = "Your request has been sent to our support team!";
                successMessage.Visible = true; // Ensure the error message is visible

                TitleTextBox.Text = "";
                ContentTextBox.Text = "";

                PromptSelfRequestsPage();
            }
            else
            {
                // Handle registration failure (e.g., display an error message)
                errorMessage.Text = "Failed to submit a request. Please try again."; // Display an error message
                errorMessage.Visible = true; // Ensure the error message is visible
            }
        }

        private void PromptSelfRequestsPage()
        {
            GoToSelfRequests.Visible = true;

            selfRequestsMessage.Text = "Watch all your requests in this page: ";
            selfRequestsMessage.Visible = true;
        }

        private void CheckUrlRedirect()
        {
            Uri pageUrl = new Uri(HttpContext.Current.Request.Url.AbsoluteUri);
            string parameter = HttpUtility.ParseQueryString(pageUrl.Query).Get("selfRequestsRedirected");

            if (parameter != null && parameter == "true")
            {
                PromptSelfRequestsPage();
            }
        }

        protected void GoToSelfRequests_Click(object sender, EventArgs e)
        {
            Response.Redirect("SelfRequests.aspx");
        }
    }
}