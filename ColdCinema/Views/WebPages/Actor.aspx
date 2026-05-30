<%@ Page Title="Actor" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="Actor.aspx.cs" Inherits="ColdCinema.Views.WebPages.Actor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Generic Page Style Sheet --->
    <link href="../StyleSheets/ActorDesign.css" rel="stylesheet" />
    <!-- Generic Page JavaScript --->
    <script src="../Scripts/ActorLoader.js" defer="defer"></script>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="main-container">
        <div id="actor-details" class="actor-container">
            <div class="left-section">
                <div class="main-details">
                    <img id="actor-photo" class="actor-photo" src="#" alt="Actor Photo" />
                    <div class="actor-details">
                        <h1 id="actor-name">Loading...</h1>
                        <span id="actor-years">Loading...</span>
                        <span id="actor-known-for-outer">Main department: <span id="actor-known-for">Loading...</span></span>
                        <span id="actor-bio-span">Biography:</span>
                        <p id="actor-bio"></p>
                    </div>
                </div>
                <!-- Gallery Inserted Here Via JS -->
            </div>
            <div class="right-section">
                <span id="alias-header">Also Known As:</span>
                <div class="names-list" id="actor-also-known-as"></div>
            </div>

        </div>

        <div class="actor-movies">
            <h2>Know For These Movies:</h2>
            <div id="movie-toolbar">
                <input type="text" id="movie-search" placeholder="Search movies..." />
                <div id="sort-options">
                    <label>
                        <input type="radio" name="sort" value="title" checked>
                        <span><i class="fa-solid fa-arrow-down-a-z"></i> Alphabetical</span>
                    </label>
                    <label>
                        <input type="radio" name="sort" value="popularity">
                        <span><i class="fa-solid fa-arrow-down-short-wide"></i> Popularity</span>
                    </label>
                    <label>
                        <input type="radio" name="sort" value="release_date">
                        <span><i class="fa-solid fa-arrow-down-1-9"></i> Release Date</span>
                    </label>
                </div>
            </div>
            <div id="actor-movie-list" class="movie-list"></div>
        </div>

    </div>
</asp:Content>
