using ColdCinema.Controllers;
using ColdCinema.Models.Classes;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class ManageRequests : System.Web.UI.Page
    {
        public SupportSystemXmlModel sXml = SupportRequestsController.CreateInstance();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || !(int.Parse(Session["RoleID"].ToString()) == 6 || int.Parse(Session["RoleID"].ToString()) == 4))
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in or RoleID do not match
            }

            // Set the modal to be hidden at page-load or after postback
            replyModal.Style.Add("display", "none");

            // Set every control message to be hidden
            closeSuccess.Visible = false;
            closeFail.Visible = false;
            deleteSuccess.Visible = false;
            deleteFail.Visible = false;
            openSuccess.Visible = false;
            openFail.Visible = false;

            emptyReplyError.Visible = false;

            if (!IsPostBack)
            {
                LoadTableInfo();
            }
        }


        protected void LoadTableInfo()
        {
            List<Request> requests = SupportRequestsController.GetAllRequests(sXml);

            // Bind the data to the front-end using DataTables
            requestsTableDataRepeater.DataSource = requests;
            requestsTableDataRepeater.DataBind();
        }


        protected void LoadReplies(string requestId)
        {
            List<Message> messages = SupportRequestsController.GetChatHistory(sXml, requestId);

            repliesListRepeater.DataSource = messages;
            repliesListRepeater.DataBind();
        }





        protected void Inspect_ServerClick(object sender, EventArgs e)
        {
            if (hiddenRequestIDField.Value == "") return;

            if (hiddenRequestStatusField.Value == "Closed")
            {
                hiddenRequestIDField.Value = "";
                return;
            }


            RequestIDLabel.InnerText = hiddenRequestIDField.Value;
            UserIDLabel.InnerText = hiddenUserIDField.Value;
            UsernameLabel.InnerText = hiddenUsernameField.Value;
            RequestTitleLabel.InnerText = hiddenRequestTitleField.Value;

            LoadReplies(hiddenRequestIDField.Value);


            replyModal.Style.Add("display", "block");
        }


        protected void SendReply_Click(object sender, EventArgs e)
        {
            string requestId = hiddenRequestIDField.Value;
            string replyText = ReplyTextBox.Text;

            if (replyText == string.Empty)
            {
                emptyReplyError.Text = "Your message is limited to 5000 characters and cannot be empty.";
                emptyReplyError.Visible = true;
                replyModal.Style.Add("display", "block");
                return;
            }

            if (SupportRequestsController.AddReply(sXml, requestId, replyText, true))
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


        protected void CloseRequest_Click(object sender, EventArgs e)
        {
            string requestId = hiddenRequestIDField.Value;

            if (SupportRequestsController.CloseRequest(sXml, requestId))
            {
                closeSuccess.Text = $"Successfully closed request: {requestId}.";
                closeSuccess.Visible = true;

                LoadTableInfo();
            }
            else
            {
                closeFail.Text = $"Failed to close request: {requestId}.";
                closeFail.Visible = true;
            }

            hiddenRequestIDField.Value = "";
        }


        protected void OpenRequest_Click(object sender, EventArgs e)
        {
            string requestId = hiddenRequestIDField.Value;
          
            if (SupportRequestsController.OpenRequest(sXml, requestId))
            {
                LoadTableInfo();
                openSuccess.Text = $"Successfully opened request: {requestId}.";
                openSuccess.Visible = true;
            }
            else
            {
                openFail.Text = $"Failed to open request: {requestId}.";
                openFail.Visible = true;
            }

            hiddenRequestIDField.Value = "";
        }


        protected void DeleteRequest_Click(object sender, EventArgs e)
        {
            string requestId = hiddenRequestIDField.Value;

            if (SupportRequestsController.DeleteRequest(sXml, requestId))
            {
                closeSuccess.Text = $"Successfully deleted request: {requestId}.";
                closeSuccess.Visible = true;

                LoadTableInfo();

                
            }
            else
            {
                closeFail.Text = $"Failed to delete request: {requestId}! This Request might be deleted already.";
                closeFail.Visible = true;
            }

            hiddenRequestIDField.Value = "";
        }
    }
}