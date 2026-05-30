<%@ Page Title="Discover" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="Discover.aspx.cs" Inherits="ColdCinema.Views.WebPages.Discover" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../StyleSheets/DiscoverDesign.css" rel="stylesheet" />

    <!-- jQuery JavaScript -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <script src="../Scripts/OverflowAnimation.js"></script>
    <script src="../Scripts/GenreTitleClick.js"></script>
    <script src="../Scripts/DiscoverRimActivation.js"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<form id="discoverForm" runat="server">
<div class="discover-container">
    <div class="title-container">
        <h1>Discover Movies In Cold Cinema</h1>
    </div>
    <div class="discover-content">

        <div class="discover-section" id="recommendedDiv">
            <h2>You Will Most Likely Love:</h2>
            <div class="movie-gallery">
                <asp:Repeater runat="server" ID="RecommendedRepeater">
                    <ItemTemplate>
                        <div class="movie-outer-card">
                            <div class="movie-card">
                                <a href="Movie.aspx?movieId=<%#Eval("Movie.TMDbID") %>">
                                    <div class="movie-image-div">
                                        <img class="movie-image" src="<%#Eval("Movie.PosterPath") %>" />
                                    </div>
                                    <div class="movie-info">
                                        <div class="movie-title"><span class="title-text"><%#Eval("Movie.EntityName") %></span></div>
                                        <div class="movie-year"><span class="year-number"><%#(DateTime.TryParse(Eval("Movie.ReleaseDate").ToString(), out DateTime releaseDate) ? releaseDate.ToString("yyyy") : "") %></span></div>
                                        <div class="movie-stat">Match: <span class="stat-number"><%#Eval("MatchPercent") %></span> points</div>
                                    </div>
                                </a>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>



        <div class="section-seperator"></div>



        <div class="discover-section" id="genreSpesificDiv">
            <h2>Based On Your Selected Genres:</h2>

            <div class="genre-recommendation" id="genre1Div">
                <h3 id="genre1title"><span runat="server" class="genre-name" id="genreName1"></span></h3>
                <div class="movie-gallery" id="genreGallery1">
                    <asp:Repeater runat="server" ID="Genre1Repeater">
                       <ItemTemplate>
                            <div class="movie-outer-card">
                                <div class="movie-card">
                                    <a href="Movie.aspx?movieId=<%#Eval("Movie.TMDbID") %>">
                                        <div class="movie-image-div">
                                            <img class="movie-image" src="<%#Eval("Movie.PosterPath") %>" />
                                        </div>
                                        <div class="movie-info">
                                            <div class="movie-title"><span class="title-text"><%#Eval("Movie.EntityName") %></span></div>
                                            <div class="movie-year"><span class="year-number"><%#(DateTime.TryParse(Eval("Movie.ReleaseDate").ToString(), out DateTime releaseDate) ? releaseDate.ToString("yyyy") : "")%></span></div>
                                            <div class="movie-stat">Match: <span class="stat-number"><%#Eval("MatchPercent") %></span> points</div>
                                        </div>
                                    </a>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>


            <div class="genre-recommendation" id="genre2Div">
                <h3 id="genre2title"><span runat="server" class="genre-name" id="genreName2"></span></h3>
                <div class="movie-gallery" id="genreGallery2">
                    <asp:Repeater runat="server" ID="Genre2Repeater">
                        <ItemTemplate>
                            <div class="movie-outer-card">
                                <div class="movie-card">
                                    <a href="Movie.aspx?movieId=<%#Eval("Movie.TMDbID") %>">
                                        <div class="movie-image-div">
                                            <img class="movie-image" src="<%#Eval("Movie.PosterPath") %>" />
                                        </div>
                                        <div class="movie-info">
                                            <div class="movie-title"><span class="title-text"><%#Eval("Movie.EntityName") %></span></div>
                                            <div class="movie-year"><span class="year-number"><%#(DateTime.TryParse(Eval("Movie.ReleaseDate").ToString(), out DateTime releaseDate) ? releaseDate.ToString("yyyy") : "")%></span></div>
                                            <div class="movie-stat">Match: <span class="stat-number"><%#Eval("MatchPercent") %></span> points</div>
                                        </div>
                                    </a>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>


            <div class="genre-recommendation" id="genre3Div">
                <h3 id="genre3title"><span runat="server" class="genre-name" id="genreName3"></span></h3>
                <div class="movie-gallery" id="genreGallery3">
                    <asp:Repeater runat="server" ID="Genre3Repeater">
                        <ItemTemplate>
                            <div class="movie-outer-card">
                                <div class="movie-card">
                                    <a href="Movie.aspx?movieId=<%#Eval("Movie.TMDbID") %>">
                                        <div class="movie-image-div">
                                            <img class="movie-image" src="<%#Eval("Movie.PosterPath") %>" />
                                        </div>
                                        <div class="movie-info">
                                            <div class="movie-title"><span class="title-text"><%#Eval("Movie.EntityName") %></span></div>
                                            <div class="movie-year"><span class="year-number"><%#(DateTime.TryParse(Eval("Movie.ReleaseDate").ToString(), out DateTime releaseDate) ? releaseDate.ToString("yyyy") : "")%></span></div>
                                            <div class="movie-stat">Match: <span class="stat-number"><%#Eval("MatchPercent") %></span> points</div>
                                        </div>
                                    </a>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

        </div>



        <div class="section-seperator"></div>



        <div class="discover-section" id="ratedMoviesDiv">
            <h2>Movies With Your Highest Ratings:</h2>
            <div class="movie-gallery">
                <asp:Repeater runat="server" ID="RatedRepeater">
                    <ItemTemplate>
                        <div class="movie-outer-card">
                            <div class="movie-card">
                                <a href="Movie.aspx?movieId=<%#Eval("Movie.TMDbID") %>">
                                    <div class="movie-image-div">
                                        <img class="movie-image" src="<%#Eval("Movie.PosterPath") %>" />
                                    </div>
                                    <div class="movie-info">
                                        <div class="movie-title"><span class="title-text"><%#Eval("Movie.EntityName") %></span></div>
                                        <div class="movie-year"><span class="year-number"><%#(DateTime.TryParse(Eval("Movie.ReleaseDate").ToString(), out DateTime releaseDate) ? releaseDate.ToString("yyyy") : "") %></span></div>
                                        <div class="movie-stat">Your Rate: <span class="stat-number"><%#Eval("Rating") %></span> <i class="fa-solid fa-star"></i></div>
                                    </div>
                                </a>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

    </div>

    <div class="section-seperator"></div>

    <div class="links">
        <div class="link-suggestion">You can update your preferences to change your custom recommendation in the <a href="EditPreferences.aspx">Edit Preferences Page</a>.</div>
        <div class="link-suggestion">Search for new movies in the <a href="SearchResults.aspx">Search Page</a> or find existing ones to change your ratings.</div>
    </div>

</div>
</form>
</asp:Content>
