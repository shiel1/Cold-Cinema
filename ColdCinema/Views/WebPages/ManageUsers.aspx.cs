using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ColdCinema.Controllers.XmlSettlementsParser;

namespace ColdCinema.Views.WebPages
{
    public partial class ManageUsers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || int.Parse(Session["RoleID"].ToString()) != 6)
            {
                Response.Redirect("HomePage.aspx"); // Redirect to homepage if not logged in or RoleID do not match
            }

            if (!IsPostBack)
            {
                LoadSettlements();
                LoadTableInfo();
            }

            // Handle delete button press calls
            string eventTarget = Request["__EVENTTARGET"];
            string eventArgument = Request["__EVENTARGUMENT"];
            if (eventTarget == "deleteUser")
                DeleteUser(eventArgument);

        }

        public void LoadSettlements()
        {
            List<Settlement> settlements = XmlSettlementsParser.GetSettlementsFromXml();

            // Bind the settlements list to the Repeater control
            SettlementRepeater.DataSource = settlements;
            SettlementRepeater.DataBind();
        }

        protected void LoadTableInfo()
        {
            DataTable usersTableData = ManageUsersController.GetTblUsers();

            // Bind the data to the front-end using DataTables
            usersTableDataRepeater.DataSource = usersTableData;
            usersTableDataRepeater.DataBind();
        }

        public string HidePasswordByRoleID(string roleID, string password)
        {
            if (roleID != "6")
                return password;
            else
            {
                string hidden = "";
                foreach (char c in password)
                    hidden += "*";
                return hidden;
            }
        }

        public string ConvertRoleID(string roleID)
        {
            return roleID == "2" ? "2 - Registered" : roleID == "3" ? "3 - Company Promoter" : roleID == "4" ? "4 - Support Team" : roleID == "5" ? "5 - Theater Manager" : roleID == "6" ? "6 - Administrator" : "Unknown";
        }



        // Save changes to the database for the selected user
        protected void SaveChanges_Click(object sender, EventArgs e)
        {
            long userID = long.Parse(hiddenUserIDField.Value.Substring(0, hiddenUserIDField.Value.Length - 1));
            string newUsername = UsernameTextBox.Text;
            string newPassword = PasswordTextBox.Text;
            string newEmail = EmailTextBox.Text;
            string newSettlement = Request.Form["settlementDropDown"];
            int newRoleID = int.Parse(RoleIdDropdown.SelectedValue);

            User user = ManageUsersController.GetUserInfo(userID);

            if (newUsername == "") newUsername = user.Username;
            if (newPassword == "") newPassword = user.Password;
            if (newEmail == "") newEmail = user.Email;
            if (newSettlement == "") newSettlement = user.City;

            if (ManageUsersController.UpdateAccount(userID, newUsername, newPassword, newEmail, newSettlement, newRoleID))
            {
                successEditMessage.Text = $"Successfully updated account information: {newUsername}.";
                successEditMessage.Visible = true;

                // Reload the table to show changes
                LoadTableInfo();
            }
            else
            {
                // Handle the error (e.g., display a message)
                errorEditMessage.Text = $"Failed to update account information of {newUsername}.";
                errorEditMessage.Visible = true;
            }

            hiddenUserIDField.Value = "";
            UsernameTextBox.Text = "";
            PasswordTextBox.Text = "";
            EmailTextBox.Text = "";
            // Auto settlement reset
            RoleIdDropdown.SelectedIndex = 0;
        }

        // Delete user from the database
        protected void DeleteUser(string userID)
        {
            if (ManageUsersController.DeleteAccount(long.Parse(hiddenUserIDField.Value.Substring(0, hiddenUserIDField.Value.Length - 1))))
            {
                deleteSuccess.Text = $"Successfully deleted account: {userID}.";
                deleteSuccess.Visible = true;

                // Reload the table to show changes
                LoadTableInfo();
            }
            else
            {
                // Handle the error (e.g., display a message)
                deleteFail.Text = $"Failed to delete account: {userID}.";
                deleteFail.Visible = true;
            }
        }
    }
}