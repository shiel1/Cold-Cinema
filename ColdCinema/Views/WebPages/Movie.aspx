<%@ Page Title="Movie" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="Movie.aspx.cs" Inherits="ColdCinema.Views.WebPages.Movie" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Generic Page Style Sheet --->
    <link href="../StyleSheets/MovieDesign.css" rel="stylesheet" />

    <!-- jQuery JavaScript -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <!-- Statistics JavaScript (for ratings) --->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        var ratingCounts = <%=jsRatingArr%>;
    </script>
    <script src="../Scripts/RatingStatistics.js" defer="defer"></script>

    <!-- Generic Page JavaScript --->
    <script src="../Scripts/MovieLoader.js" defer="defer"></script>

    <!-- Error Style and JS -->
    <link href="../StyleSheets/Warnings.css" rel="stylesheet" />
    <script src="../Scripts/CloseWarnings.js" defer="defer"></script>

    <!-- Stars Rating System Styles & JavaScript -->
    <script src="../Scripts/StarsRatingSystem.js" defer="defer"></script>

    <!-- Special Rating System Style Sheet & JavaScript -->
    <link href="../StyleSheets/SpecialRatingSystem.css" rel="stylesheet" />

    <!-- Assign Values To Style Variables + ColorThief And Color Palette Picker --->
    <script src="../Scripts/SetCssVariables.js" defer="defer"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/color-thief/2.3.0/color-thief.umd.js"></script>
    <script src="../Scripts/ColorThief.js" defer="defer"></script>

    <script>
        function submitRateForm() {
            __doPostBack('RateBtn', ''); // Triggers the postback for the button
        }
    </script>

    <script defer="defer">
        function generateLink(movieNameInjector) {
            // Create the main URL by replacing whitespace with '-'
            const mainUrl = `https://ww25.soap2day.day/${movieNameInjector.replace(/\s+/g, '-')}-soap2day/`;

            const watchLink = document.getElementById('watch-link');
            if (watchLink)
                watchLink.href = mainUrl;
        }
    </script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<form id="movieForm" runat="server">
<div runat="server" id="InvalidIDWarningDiv" ClientIDMode="static">
    <div class="warning">
        <div class="main-warning-text">
            <i class="fa-solid fa-triangle-exclamation"></i>
            <span class="warning-text">Rating functions and companies are disabled due to missing data about this movie in our database!</span>
        </div>     
        <i id="closeInvalidIDWarning" class="fa-regular fa-circle-xmark"></i>
    </div>
</div>

<div runat="server" id="GuestWarningDiv" ClientIDMode="static">
    <div class="warning">
        <div class="main-warning-text">
            <i class="fa-solid fa-triangle-exclamation"></i>
            <span class="warning-text">Rating is disabled! Please log in to use this function.</span>
        </div>     
        <i id="closeGuestWarning" class="fa-regular fa-circle-xmark"></i>
    </div>
</div>

<div id="specialcarddivSpiderman"></div>
<div id="specialcarddivAvengers"></div>

<div class="main-container">
    <div class="movie-info-container">
        <div class="movie-info-background">
            <img id="background-poster" src="#" crossorigin="anonymous" class="background-poster-img">
        </div>

        <div class="movie-info">
            <div class="top-info">
                <div class="poster-section">
                    <img id="poster" src="#" crossorigin="anonymous" class="poster-img">
                </div>

                <div class="text-section">
                    <div class="main-info">
                        <div class="title-info">
                            <div class="title"><h1 id="movie-title">Movie Title</h1></div>
                            <div class="year">(<span id="year"></span>)</div>
                            <div runat="server" id="soap_2_day" class="watch-movie"><a href="#" target="_blank" id="watch-link"><i class="fa-solid fa-circle-play fa-xl"></i> Watch</a></div>
                        </div>
                        <div class="subtitle-info">
                            <div class="release-date"><strong>Release Date: </strong><span id="release-date"></span></div>
                            <div class="genres"><strong>Genres: </strong><span id="genres"></span>.</div>
                            <div class="runtime"><strong>Length: </strong><span id="full-runtime"></span></div>
                            <div class="company"><strong>Company: </strong><span runat="server" id="companyName"></span></div>
                        </div>
                        <div class="stats-info">
                            <div class="rating-canvas" id="openGraph">
                                <span id="ratingValue" runat="server"></span>
                            </div>
                            <div class="rating-text"><span id="ratingCount" runat="server"></span> users rated this movie</div>
                            <div class="your-rating" id="loggedUserRating" runat="server" ClientIDMode="static">
                                <div id="starscontainer">
                                    <div class="rating-stars">
                                        <!-- Stars Will Inject By Javascript -->                                   
                                    </div>
                                </div>
                                <span class="rating-number">0</span>
                                <input type="hidden" runat="server" id="selectedRating" value="0" ClientIDMode="static" >
                                <div id="ratebtndiv" class="rating-button-div"></div>
                                <div class="rating-saving-msg"><asp:Label ID="SaveMessage" runat="server" ForeColor="#ffffff" Visible="False"></asp:Label></div>
                            </div>
                        </div>
                        <div class="stats-graph" id="statsGraph">
                            <canvas id="ratingBarChart" width="500" height="260"></canvas>
                        </div>
                        <div class="overview">
                            <div class="overview-h3">Overview:</div>
                            <div class="overview-text"><span id="description"></span></div>
                        </div>
                    </div>             
                </div>
            </div>
            <div class="bottom-info">
                <div class="secondary-info">
                    <div class="crew-h3">Top 20 Crew Members:</div>
                    <div class="crew-info">
                        <div class="crew-grid">
                        </div>
                        <div class="total-crew-count"><span id="crew-count"></span> total crew members</div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div class="movie-actors-container">
        <div class="actors-h3">Top 15 Cast Members:</div>
        <div id="actors-gallery">
        </div>
    </div>

    <div class="section-seperator"></div>

    <div class="movie-media-container">
        <div class="video-block">
            <div class="trailer-block">
                <div class="trailer-h3">Trailer:</div>
                <div id="trailer-video"></div>
            </div>
            <div class="trailer-block">
                <div class="trailer-h3">Promotion:</div>
                <div id="documentary-video"></div>
            </div>
        </div>

       <div class="section-seperator"></div>


        <div class="gallery-block">
            <div class="gallery-h3">Gallery:</div>
            <div id="gallery-content">
            </div>
        </div>
    </div>
</div>
</form>
</asp:Content>
