<%@ Page Title="Login" Language="C#" MasterPageFile="~/Views/WebPages/PortalMP.Master" AutoEventWireup="true" CodeBehind="PromotersLogin.aspx.cs" Inherits="PromotersPortalApp.Views.WebPages.PromotersLogin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Page CSS -->
    <link href="../StyleSheets/Login.css" rel="stylesheet" />
    <link href="../StyleSheets/TogglePassword.css" rel="stylesheet" />

    <!-- Page JavaScript -->
    <script src="../Scripts/TogglePassword.js"></script>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-container" style="margin: 140px auto;">
        <h2>Login as promoter</h2>       
        <div id="username-login-form" class="login-form">
            <asp:TextBox ID="UsernameTextBox" runat="server" Placeholder="Username" CssClass="input-field" Required="true" />
            <asp:TextBox ID="EmailTextBox" runat="server" Placeholder="Email" CssClass="input-field" Required="true" />
            <div style="display:flex; align-items:center">
                <div style="width:456px"><asp:TextBox ID="PasswordTextBox" runat="server" TextMode="Password" Placeholder="Password" CssClass="input-field" Required="true" /></div>
                <div class="togglePasswordDiv"><!-- Button For Toggling Password Visibility --></div>
            </div>
            <div class="buttonDiv"><asp:Button ID="LoginButton" runat="server" Text="Login" CssClass="login-button" OnClick="LoginButton_Click" /></div>
            <asp:Label ID="LoginError" runat="server" CssClass="error-msg" />
        </div>                   
    </div>
</asp:Content>
