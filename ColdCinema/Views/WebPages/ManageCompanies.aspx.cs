using ColdCinema.Controllers;
using ColdCinema.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ColdCinema.Views.WebPages
{
    public partial class ManageCompanies : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || int.Parse(Session["RoleID"].ToString()) != 6)
                Response.Redirect("HomePage.aspx");

            requiredError.Visible = false;
            successMessage.Visible = false;
            errorMessage.Visible = false;
            userError.Visible = false;
            successDeleteMessage.Visible = false;
            failDeleteMessage.Visible = false;
            confirmDeleteDiv.Style.Add("display", "none");

            if (!IsPostBack)
                LoadCompanies();
        }

        private void LoadCompanies()
        {
            CompaniesRepeater.DataSource = ManageCompaniesController.GetAllCompanies();
            CompaniesRepeater.DataBind();
        }

        private void LoadUsersSearchResults(List<User> users)
        {
            SearchResultsRepeater.DataSource = users;
            SearchResultsRepeater.DataBind();
        }

        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                // Filter movies based on the search query
                var filteredUsers = ManageCompaniesController.GetAllUsers().Where(m => (m.Username+ m.Email + m.UserID).ToLower().Contains(searchQuery)).ToList();

                // Bind the filtered list to the Repeater
                LoadUsersSearchResults(filteredUsers);
            }
            else
            {
                LoadUsersSearchResults(null);
            }
        }

        protected void SelectUser_Command(object sender, CommandEventArgs e)
        {
            long userID = long.Parse(e.CommandArgument.ToString());
            if (!ManageCompaniesController.CheckIfUserIsPromoter(userID))
            {
                SelectedUserLabel.InnerText = userID.ToString();
            }
            else
            {
                SelectedUserLabel.InnerText = "";
                userError.Text = "This user already tie to an existing company!";
                userError.Visible = true;
            }
        }

        protected void BtnClear_Click(object sender, EventArgs e)
        {
            LoadUsersSearchResults(null);
            txtSearch.Text = "";
        }

        protected void SaveCompany_Click(object sender, EventArgs e)
        {
            string companyName = NameTextBox.Text.Trim();
            string representativeID = SelectedUserLabel.InnerText.Trim();

            if (string.IsNullOrEmpty(companyName) || string.IsNullOrEmpty(representativeID))
            {
                requiredError.Text = "Company name and promoter / representative are required!";
                requiredError.Visible = true;
            }
            else
            {
                if (ManageCompaniesController.SaveCompany(new Company(companyName, long.Parse(representativeID))))
                {
                    successMessage.Text = "Company Saved!";
                    successMessage.Visible = true;
                    LoadCompanies();
                }
                else
                {
                    errorMessage.Text = "There was an error while trying to save the company!";
                    errorMessage.Visible = true;
                }
            }
        }

        protected void DeleteCompany_Command(object sender, CommandEventArgs e)
        {
            hiddenCompanyIDField.Value = e.CommandArgument.ToString();
            confirmDeleteDiv.Style.Add("display", "flex");
        }

        protected void ConfirmDelete_Click(object sender, EventArgs e)
        {
            long companyID = long.Parse(hiddenCompanyIDField.Value);

            if (ManageCompaniesController.DeleteCompany(companyID))
            {
                successDeleteMessage.Text = $"Successfully deleted company: {companyID}.";
                successDeleteMessage.Visible = true;
                LoadCompanies();
            }
            else
            {
                failDeleteMessage.Text = $"There was an error while trying to delete the company!";
                failDeleteMessage.Visible = true;
            }

            hiddenCompanyIDField.Value = "";
            confirmDeleteDiv.Style.Add("display", "none");
        }

        protected void CancelDelete_Click(object sender, EventArgs e)
        {
            hiddenCompanyIDField.Value = "";
            confirmDeleteDiv.Style.Add("display", "none");
        }
    }
}