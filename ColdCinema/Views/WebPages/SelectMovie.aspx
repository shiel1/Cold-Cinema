<%@ Page Title="Purchase Tickets" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="SelectMovie.aspx.cs" Inherits="ColdCinema.Views.WebPages.SelectMovie" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../Scripts/SelectMovieScript.js"></script>
    <link href="../StyleSheets/SelectMovieStyle.css" rel="stylesheet" />
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
        <form id="form1" runat="server">
        <div class="CO0">
            <h1>Purchase Tickets In Cold Cinema</h1>

            <h2>Select a Theater:</h2>
            <asp:DropDownList ID="theaterSelect" runat="server" DataTextField="TheaterName" DataValueField="TheaterID" />
            <asp:Button ID="BtnSelectTheater" runat="server" Text="Select Theater" OnClick="BtnSelectTheater_Click" />

            <h2>Select From Available Screenings:</h2>
            <div id="movieSection" runat="server" visible="false" class="CO1">
                <div class="day-tabs" id="dayTabs" runat="server" ClientIDMode="Static">
                    <!-- Buttons will be injected here -->
                </div>

                <div class="movie-days-wrapper">
                    <div class="movie-days-container" id="movieDaysContainer">
                        <!-- Dynamic day blocks will be injected here -->
                    </div>
                </div>

                <asp:HiddenField runat="server" ID="SelectedScreening" ClientIDMode="Static" Value="" />
                <asp:Button ID="BtnBuyTickets" runat="server" CssClass="btn-primary" Text="Buy Tickets" OnClientClick="return checkScreening();" OnClick="BtnBuyTickets_Click" ClientIDMode="Static" />
            </div>
        </div>
    </form>
</asp:Content>
