<%@ Page Title="Request Support" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="RequestSupport.aspx.cs" Inherits="ColdCinema.Views.WebPages.RequestSupport" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <!-- Page CSS -->
    <link href="../StyleSheets/SupportSystem.css" rel="stylesheet" />
    
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="support-container">
    <h2>Send Support Requests</h2>
    
    <form id="supportForm" runat="server">
        <div class="form-group">
            <label for="TitleTextBox">Title:</label>
            <asp:TextBox ID="TitleTextBox" runat="server" CssClass="form-control" required="required"></asp:TextBox>
            <asp:RegularExpressionValidator ID="titleValidator" runat="server"
                ControlToValidate="TitleTextBox" 
                ValidationExpression="^[a-zA-Z0-9_:.,?! ]{4,128}$"
                ErrorMessage="Title must be 4-128 characters long and cannot contain special symbols."
                ForeColor="#caa4ff" Display="Dynamic" />
        </div>

        <div class="form-group">
            <label for="ContentTextBox">Message Content:</label>
            <asp:TextBox ID="ContentTextBox" runat="server" TextMode="MultiLine" CssClass="form-control" required="required" placeholder="Type your message here..."></asp:TextBox>
            <asp:RegularExpressionValidator ID="contentValidator" runat="server"
                ControlToValidate="ContentTextBox"
                ValidationExpression="^(.|\n){1,5000}$"
                ErrorMessage="Your message is limited to 5000 characters and cannot be empty."
                ForeColor="#caa4ff" Display="Dynamic" />
        </div>



        <div class="buttonOuterDiv"><div class="buttonDiv"><asp:Button ID="SubmitButton" runat="server" Text="Submit" OnClick="SubmitButton_Click" CssClass="btn btn-primary"/></div></div>

        <asp:Label ID="successMessage" runat="server" ForeColor="#00ffb7" Visible="False"></asp:Label>
        <asp:Label ID="errorMessage" runat="server" ForeColor="#caa4ff" Visible="False"></asp:Label>

        <br />

        <div style="display: flex; flex-direction:column">
            <asp:Label ID="selfRequestsMessage" runat="server" ForeColor="#da9ffe" Visible="False"></asp:Label>
            <asp:Button ID="GoToSelfRequests" UseSubmitBehavior="false" runat="server" Text="Your Requests" OnClick="GoToSelfRequests_Click" CssClass="redirect-btn" ClientIDMode="Static" Visible="false"  />
        </div>
        
    </form>
    </div>
</asp:Content>
