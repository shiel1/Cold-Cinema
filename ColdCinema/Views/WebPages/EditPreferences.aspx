<%@ Page Title="Your Preferences" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="EditPreferences.aspx.cs" Inherits="ColdCinema.Views.WebPages.EditPreferences" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- External Style Sheets -->
    <link href="../StyleSheets/ElementsRemaster.css" rel="stylesheet" />
    <link href="../StyleSheets/ContainersAndForms.css" rel="stylesheet" />

    <!-- Page Style Sheets -->
    <link href="../StyleSheets/EditPreferences.css" rel="stylesheet" />

    <!-- Slider CSS and JS -->
    <link href="../StyleSheets/DoubleSlider.css" rel="stylesheet" />
    <script src="../Scripts/DoubleSlider.js" defer="defer"></script>

    <!-- Genres CSS and JS -->
    <link href="../StyleSheets/GenresStyle.css" rel="stylesheet" />
    <script src="../Scripts/GenresScript.js"></script>

    <!-- Actors CSS and JS -->
    <link href="../StyleSheets/ActorsStyle.css" rel="stylesheet" />
    <script src="../Scripts/ActorsScript.js"></script>

    <!-- Error Style and JS -->
    <link href="../StyleSheets/Warnings.css" rel="stylesheet" />
    <script src="../Scripts/CloseWarnings.js" defer="defer"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<div runat="server" id="LackOfDataDiv" ClientIDMode="static">
    <div class="warning">
        <div class="main-warning-text">
            <i class="fa-solid fa-triangle-exclamation"></i>
            <span class="warning-text">Failed fetching customized recommendations due to lack of data. To use the 'Discover' feature fill out your preferences below.</span>
        </div>
        <i id="closeLackOfDataWarning" class="fa-regular fa-circle-xmark"></i>
    </div>
</div>


<div class="preference-container">
    <h1 class="big-title">Set Your Preferences</h1>

    <form id="preferenceForm" runat="server" method="post">
        <!-- Section 1: Preferred Movie Length -->
        <div class="slider-container">
            <h2>Select Movie Length Range:</h2>
            <asp:Label ID="durationFirstTime" runat="server" ForeColor="#00b4be" Visible="False" />
            <div class="slider-holder">
                <div class="range-slider">
                    <input type="range" id="min-slider" name="min-slider" min="0" max="240" value="<%=minValue %>" step="10" class="slider" <%=isDisabled %> />
                    <input type="range" id="max-slider" name="max-slider" min="0" max="240" value="<%=maxValue %>" step="10" class="slider" <%=isDisabled %> />
                </div>                
                <div class="slider-values"><span id="min-value"><%=minValue %> min</span> to <span id="max-value"><%=maxValue %> min</span></div>
            </div>
            <div class="slider-cancel">
                <input type="checkbox" id="no-preference" name="no-preference" <%=durationIsChecked %> />
                <label for="no-preference">Size doesn't matter ;)</label>
            </div>
            <asp:Button ID="saveDuration" runat="server" Class="btn-custom" Text="Save Duration" OnClick="SaveDuration_Click" />
            <asp:Label ID="durationSuccessMessage" runat="server" ForeColor="#00ffb7" Visible="False" />
            <asp:Label ID="durationFailMessage" runat="server" ForeColor="#caa4ff" Visible="False" />
        </div>



        <!-- Section 2: Preferred Genres -->
        <div class="genre-container">
            <h2>Select Your Preferred Genres:</h2>
            <asp:Label ID="genresFirstTime" runat="server" ForeColor="#00b4be" Visible="False" />
            <div class="genre-box"><!-- Genres will be dynamically added here by JavaScript --></div>
            <div class="genre-buttons">
                <asp:Button ID="saveGenres" runat="server" Class="btn-custom" Text="Save Selection" OnClick="SaveGenres_Click" />
                <button type="button" id="deselectAllBtn" class="deselect-all-btn">Deselect All</button>
            </div>
            <asp:Label ID="genresSuccessMessage" runat="server" ForeColor="#00ffb7" Visible="False" />
            <asp:Label ID="genresFailMessage" runat="server" ForeColor="#caa4ff" Visible="False" />
        </div>



        <!-- Section 3: Preferred Actors -->
        <div class="actor-container">
            <div id="actors-section" style="display: flex; flex-direction: column;">
                <h2>Select Your Favorite Actors:</h2>
                <asp:Label ID="actorsFirstTime" runat="server" ForeColor="#00b4be" Visible="False" />
                <input type="text" id="actor-search" placeholder="Search for actors...">
                <ul id="actor-search-results"><!-- Actors searching will be dynamically added here by JavaScript --></ul>
                <div id="selected-actors"><!-- Actors selection will be added here by clicking on the search results --></div>
            </div>
            <div class="actors-buttons">
                <asp:Button ID="saveActors" runat="server" Class="btn-custom" Text="Save Selection" OnClick="SaveActors_Click" ClientIDMode="Static" />
                <button type="button" id="deselect-actors" class="deselect-all-btn">Deselect All</button>
            </div>
            <asp:Label ID="actorsSuccessMessage" runat="server" ForeColor="#00ffb7" Visible="False" />
            <asp:Label ID="actorsFailMessage" runat="server" ForeColor="#caa4ff" Visible="False" />
        </div>
    </form>
</div>
</asp:Content>
