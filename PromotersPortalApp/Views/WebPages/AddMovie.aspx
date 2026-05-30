<%@ Page Title="Add Movie" Language="C#" MasterPageFile="~/Views/WebPages/PortalMP.Master" AutoEventWireup="true" CodeBehind="AddMovie.aspx.cs" Inherits="PromotersPortalApp.Views.WebPages.AddMovie" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Page Style and JavaScript -->
    <link href="../StyleSheets/NewMovieForm.css" rel="stylesheet" />
    <script src="../Scripts/AddMovie.js"></script>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="movies-container">
    <div class="back-btn-div">
        <a href="ManageMovies.aspx" class="back-btn"><i class="fa-solid fa-reply fa-xl"></i><span class="white-space"></span>back</a>
    </div>

    <h2>Add Movies To Your Company</h2>

    <br />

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

    <br />

    <div id="movie-insert">
        <div class="searched-movie-div">
            <h3>Search Movie:</h3>
            <input type="text" id="movie-search" placeholder="Type movie title / Search for movies..." autocomplete="off" />
            <ul id="movie-search-list" class="search-dropdown"><!-- Movies searching will be dynamically added here by JavaScript --></ul>
        </div>
        


        <div class="selected-movie-div">
            <h3>Selected Movie:</h3>
            <div id="selectedMovieInfo" class="selected-movie-info"><!-- Movie info will be displayed here dynamically --></div>
            <asp:Button ID="SaveMovie" runat="server" Class="save-btn" Text="Submit Movie" OnClick="SaveMovie_Click" />
        </div>
        


        <div id="hiddenFieldsContainer">
            <!-- Hidden fields to store movie data -->
            <asp:HiddenField ID="selectedPosterPath" runat="server" Value="" ClientIDMode="Static" />
            <asp:HiddenField ID="selectedTitle" runat="server" Value="" ClientIDMode="Static" />
            <asp:HiddenField ID="selectedTMDBId" runat="server" Value="" ClientIDMode="Static" />
            <asp:HiddenField ID="selectedReleaseDate" runat="server" Value="" ClientIDMode="Static" />
            <asp:HiddenField ID="selectedRuntime" runat="server" Value="" ClientIDMode="Static" />
            <asp:HiddenField ID="selectedDescription" runat="server" Value="" ClientIDMode="Static" />
            <asp:HiddenField ID="selectedGenres" runat="server" Value="" ClientIDMode="Static" />
            <asp:HiddenField ID="selectedActors" runat="server" Value="" ClientIDMode="Static" />
        </div>

        

        <!-- Display Messages -->
        <div style="display: flex; flex-direction: column-reverse; margin-top: 20px;">
            <asp:Label ID="addSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
            <asp:Label ID="addFail" runat="server" ForeColor="#caa4ff" Visible="False" />
        </div>
    </div>
</div>
</asp:Content>
