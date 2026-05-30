<%@ Page Title="Content Error" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="NoExistingContent.aspx.cs" Inherits="ColdCinema.Views.WebPages.NoExistingContent" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .main-null-div{
            width: 100%;
            height: 1000px;
            display: flex;
            flex-direction: column;
            background-color: #171717db;
        }

        .title{
            font-size: 4em;
            color: #fff;
            margin: 100px 0 50px 100px;
            font-weight: 600;
        }

        .text{
            font-size: 2.5em;
            color: #ddd;
            margin: 0 0 0 180px;
        }

        .text a {
            text-decoration: none;
            color: #00b4be;
            transition: all ease 0.3s
        }

        .text a:hover {
            text-decoration: underline;
            color: #00d8e5;
        }
    </style>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="main-null-div">
        <div class="title"><span>We can't find the content you're looking for!</span></div>
        <div class="text">You tried to request a page that doesn't exist. If you believe this to be an error, let us know and contact the support team <a href="RequestSupport.aspx">here</a>.</div>
        <div runat="server" id="LogInPrompt" class="text" style="display: none;">To send a support request you need to <a href="Login.aspx">log in</a>.</div>
    </div>
</asp:Content>
