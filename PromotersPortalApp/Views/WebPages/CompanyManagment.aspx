<%@ Page Title="Company Managment" Language="C#" MasterPageFile="~/Views/WebPages/PortalMP.Master" AutoEventWireup="true" CodeBehind="CompanyManagment.aspx.cs" Inherits="PromotersPortalApp.Views.WebPages.CompanyManagment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../StyleSheets/CompanyForm.css" rel="stylesheet" />
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="company-update-container">
        <h1>Update Your Company Name:</h1>
        <div class="container-content">
            <div class="company-info">
                <div class="info-field">
                    <span class="info-text" style="margin-right: 50px;">Company ID: </span>
                    <span class="info-value" runat="server" id="CompanyIdSpan"></span>
                </div>

                <div class="info-field">
                    <span class="info-text" style="margin-right: 16px;">Company Name: </span>
                    <span class="info-value" runat="server" id="CompanyNameSpan"></span>
                </div>
            </div>

            <asp:TextBox ID="NameTextBox" runat="server" Placeholder="Company Name" CssClass="input-field" Required="true" />
            <asp:RegularExpressionValidator ID="nameValidator" runat="server"
                ControlToValidate="NameTextBox" 
                ValidationExpression="^[a-zA-Z0-9_:,. ]{2,32}$"
                ErrorMessage="Company Name must be 2-32 characters long and cannot contain special symbols."
                ForeColor="#caa4ff" Display="Dynamic" />
            <asp:Button ID="UpdateButton" runat="server" Text="Update" CssClass="update-button" OnClick="UpdateButton_Click" />
            <asp:Label ID="UpdateError" runat="server" CssClass="error-msg" />
        </div>
    </div>
</asp:Content>
