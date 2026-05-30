<%@ Page Title="Results" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="SearchResults.aspx.cs" Inherits="ColdCinema.Views.WebPages.SearchResults" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Page CSS -->
    <link href="../StyleSheets/SearchResults.css" rel="stylesheet" />

    <!-- Page JavaScript -->
    <script src="../Scripts/TabRuler.js"></script>
    <script src="../Scripts/SearchResults.js" defer="defer"></script>
    <script src="../Scripts/ActorSearchResults.js" defer="defer"></script>
    <script src="../Scripts/InPageSearch.js"></script>
    <script src="../Scripts/InPageActorSearch.js"></script>
    <script src="../Scripts/OverflowAnimation.js"></script>

    <!-- Error Style and JS -->
    <link href="../StyleSheets/Warnings.css" rel="stylesheet" />
    <script src="../Scripts/CloseWarnings.js" defer="defer"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<div runat="server" id="LackOfDataDiv" ClientIDMode="static">
    <div class="warning">
        <div class="main-warning-text">
            <i class="fa-solid fa-triangle-exclamation"></i>
            <span class="warning-text">Failed fetching customized recommendations due to lack of data. To use the 'Discover' feature rate more movies in the database.</span>
        </div>
        <i id="closeLackOfDataWarning" class="fa-regular fa-circle-xmark"></i>
    </div>
</div>

<main>
    <section class="search-tabs">
        <button class="tab-button rightBTN active" onclick="showTab('movies')">Movies</button>
        <button class="tab-button leftBTN" onclick="showTab('actors')">Actors</button>
    </section>
    
    <section class="search-results" id="SectionsContainer">
        <!-- Movie Search Section -->
        <div class="search-section" id="movies-section">
            <div class="in-page-searching">
                <div class="in-page-search-bar">
                    <input type="text" name="text" class="in-page-search-input" id="InPageSearchTextBox" placeholder="Search for movies..." autocomplete="off" />
                    <button class="srcBtn" id="manualSrcBtn">Search</button>
                </div>
                <div id="resultsDropdown">
                    <!-- Auto-Complete results will be injected here -->
                </div>
            </div>
            <h1 id="results-title"><span id="query-text"></span></h1>
            <div id="movies-grid" class="movies-grid">
                <!-- Movie Results will be injected here -->
            </div>
            <div class="results-pagination" id="pagination"></div>
            <div id="results-count" class="results-count"></div>
        </div>
        
        <!-- Actor Search Section -->
        <div class="search-section" id="actors-section">
            <div class="in-page-searching">
                <div class="in-page-search-bar">
                    <input type="text" name="text" class="in-page-search-input" id="ActorSearchTextBox" placeholder="Search for actors..." autocomplete="off" />
                    <button class="srcBtn" id="actorSrcBtn">Search</button>
                </div>
                <div id="actorResultsDropdown">
                    <!-- Auto-Complete results will be injected here -->
                </div>
            </div>
            <h1 id="actor-results-title"><span id="actor-query-text"></span></h1>
            <div id="actors-grid" class="actors-grid">
                <!-- Actor Results will be injected here -->
            </div>
            <div class="results-pagination" id="actor-pagination"></div>
            <div id="actor-results-count" class="results-count"></div>
        </div>
    </section>
</main>
</asp:Content>


