<%@ Page Title="Login" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ColdCinema.Views.WebPages.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Page CSS -->
    <link href="../StyleSheets/Login.css" rel="stylesheet" />
    <link href="../StyleSheets/TogglePassword.css" rel="stylesheet" />

    <!-- Page JavaScript -->
    <script src="../Scripts/TogglePassword.js"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="login-container" style="margin: 140px auto;">
        <h2>Login To Cold Cinema</h2>

        <form id="loginForm" runat="server">      
            <div id="username-login-form" class="login-form">
                <asp:TextBox ID="UsernameTextBox" runat="server" Placeholder="Username" CssClass="input-field" Required="true" />
                <asp:TextBox ID="EmailTextBox" runat="server" Placeholder="Email" CssClass="input-field" Required="true" />
                <div style="display:flex; align-items:center">
                    <div style="width:420px"><asp:TextBox ID="PasswordTextBox" runat="server" TextMode="Password" Placeholder="Password" CssClass="input-field" Required="true" /></div>
                    <div class="togglePasswordDiv"><!-- Button For Toggling Password Visibility --></div>
                </div>
                <div class="buttonDiv"><asp:Button ID="LoginButton" runat="server" Text="Log In" CssClass="login-button" OnClick="LoginButton_Click" /></div>
                <asp:Label ID="LoginError" runat="server" CssClass="error-msg" />
            </div>
            
        </form>
    </div>
</asp:Content>
