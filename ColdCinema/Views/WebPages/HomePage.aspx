<%@ Page Title="Cold Cinema - Home" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="ColdCinema.Views.WebPages.HomePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <!-- Page Style & JavaScript -->
    <link href="../StyleSheets/HomePage.css" rel="stylesheet" />
    <script>
        const isLoggedIn = <%= isLoggedIn.ToString().ToLower() %>;
        const movieData = <%= movieDataPasser %>;
        const screeningData = <%= screeningDataPasser %>;
    </script>
    <script src="../Scripts/HomePage.js" defer="defer"></script>

    <!-- Imported Style & JavaScript -->
    <link href="../StyleSheets/DiscoverDesign.css" rel="stylesheet" />
    <script src="../Scripts/OverflowAnimation.js"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<form runat="server" id="homeForm">

    <!-- Featured Movies Section -->
    <div class="featured-movies-div">
        <div class="new-movies-div">
            <div class="fullscreen-gallery">
                <!-- Movies carousel will be inserted here via JavaScript -->
            </div>

            <div class="position-indicator-div">
                 <div class="indicators">
                     <!-- Indicators will be inserted here via JavaScript -->
                 </div>
            </div>
            <asp:HiddenField ID="ScreeningIDHF" runat="server" ClientIDMode="Static" />
        </div>


        <div class="discover-section">
            <h2>Upcoming Movies:</h2>
            <div class="upcoming-movies-div movie-gallery">
                <!-- Upcoming movies will be inserted here via JavaScript -->
            </div>
        </div>

       <div class="section-seperator"></div>

        <div class="discover-section">
            <h2>Top Rated In Cold Cinema:</h2>
            <div class="top-rated-movies-div movie-gallery">
                <asp:Repeater runat="server" ID="TopRatedRepeater">
                    <ItemTemplate>
                        <div class="movie-outer-card">
                            <div class="movie-card">
                                <a href="Movie.aspx?movieId=<%#Eval("TMDbID") %>">
                                    <div class="movie-image-div">
                                        <img class="movie-image" src="<%#Eval("PosterPath") %>" />
                                    </div>
                                    <div class="movie-info">
                                        <div class="movie-title"><span class="title-text"><%#Eval("EntityName") %></span></div>
                                        <div class="movie-year"><span class="year-number"><%#(DateTime.TryParse(Eval("ReleaseDate").ToString(), out DateTime releaseDate) ? releaseDate.ToString("yyyy") : "") %></span></div>
                                        <div class="movie-stat"><span class="stat-number"><%#Math.Round(double.Parse(Eval("AverageRating").ToString()), 1).ToString() %></span> <i class="fa-solid fa-star"></i></div>
                                    </div>
                                </a>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</form>
</asp:Content>
