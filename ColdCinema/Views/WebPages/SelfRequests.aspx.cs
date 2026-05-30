using ColdCinema.Controllers;
using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class SelfRequests : System.Web.UI.Page
    {
        public SupportSystemXmlModel sXml = SupportRequestsController.CreateInstance();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in
            }

            // Set the new reply section to be visible at page-load or after postback
            newReplySection.Style.Add("display", "flex");

            // Set the modal to be hidden at page-load or after postback
            replyModal.Style.Add("display", "none");

            // Set the closure confirmation to be hidden at page-load or after postback
            confirmClosureDiv.Style.Add("display", "none");

            // Set every control message to be hidden
            closeSuccess.Visible = false;
            closeFail.Visible = false;
            emptyReplyError.Visible = false;

            if (!IsPostBack)
            {
                if (LoadData() <= 0)
                {
                    NoDataDiv.Visible = true;
                    regularEntry.Visible = false;
                }
                else
                {
                    NoDataDiv.Visible = false;
                    regularEntry.Visible = true;
                }
            }
        }

        protected int LoadData()
        {
            long userID = long.Parse(Session["UserID"].ToString());
            List<Request> userRequests = SupportRequestsController.GetRequestsByUser(sXml, userID);

            int records = userRequests.Count;
            if (records > 0)
            {
                openRequestsRepeater.DataSource = userRequests.Where(r => r.Status == "Open");
                openRequestsRepeater.DataBind();

                closedRequestsRepeater.DataSource = userRequests.Where(r => r.Status == "Closed");
                closedRequestsRepeater.DataBind();
            }
            return records;
        }

        protected void LoadReplies(string requestId)
        {
            List<Message> messages = SupportRequestsController.GetChatHistory(sXml, requestId);

            repliesListRepeater.DataSource = messages;
            repliesListRepeater.DataBind();
        }




        protected void OpenChat_Command(object sender, CommandEventArgs e)
        {
            string commandArgs = e.CommandArgument.ToString();
            bool isClosed = commandArgs.Substring(0, commandArgs.IndexOf('@')) == "closed";
            string requestId = commandArgs.Substring(commandArgs.IndexOf('@') + 1, commandArgs.IndexOf('_') - commandArgs.IndexOf('@') - 1);
            string requestTitle = commandArgs.Substring(commandArgs.IndexOf('_') + 1);

            RequestIDLabel.InnerText = requestId;
            RequestTitleLabel.InnerText = requestTitle;

            LoadReplies(requestId);


            replyModal.Style.Add("display", "block");

            if (isClosed) newReplySection.Style.Add("display", "none");
            else newReplySection.Style.Add("display", "flex");
        }


        protected void CloseRequest_Command(object sender, CommandEventArgs e)
        {
            hiddenRequestIDField.Value = e.CommandArgument.ToString();
            confirmClosureDiv.Style.Add("display", "flex");
        }

        protected void ConfirmClosure_Click(object sender, EventArgs e)
        {
            string requestId = hiddenRequestIDField.Value;

            if (SupportRequestsController.CloseRequest(sXml, requestId))
            {
                closeSuccess.Text = $"Successfully closed request: {requestId}.";
                closeSuccess.Visible = true;

                LoadData();
            }
            else
            {
                closeFail.Text = $"Failed to close request: {requestId}.";
                closeFail.Visible = true;
            }

            hiddenRequestIDField.Value = "";
            confirmClosureDiv.Style.Add("display", "none");
        }

        protected void CancelClosure_Click(object sender, EventArgs e)
        {
            hiddenRequestIDField.Value = "";
            confirmClosureDiv.Style.Add("display", "none");
        }


        protected void SendReply_Click(object sender, EventArgs e)
        {
            string requestId = RequestIDLabel.InnerText;
            string replyText = ReplyTextBox.Text;

            if (replyText == string.Empty)
            {
                emptyReplyError.Text = "Your message is limited to 5000 characters and cannot be empty.";
                emptyReplyError.Visible = true;
                replyModal.Style.Add("display", "block");
                return;
            }

            if (SupportRequestsController.AddReply(sXml, requestId, replyText))
            {
                // Reload the replies display to show changes
                LoadReplies(requestId);
                ReplyTextBox.Text = "";
                replyModal.Style.Add("display", "block");
            }
            else
            {
                // Handle the error (e.g., display a message)
                errorReplyMessage.Text = $"Failed to create a reply to {requestId}! This Request might be closed or deleted.";
                errorReplyMessage.Visible = true;
            }
        }



        protected void NewRequest_Click(object sender, EventArgs e)
        {
            Response.Redirect("RequestSupport.aspx?selfRequestsRedirected=true");
        }
    }
}