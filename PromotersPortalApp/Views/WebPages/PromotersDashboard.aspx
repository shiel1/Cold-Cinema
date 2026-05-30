<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Views/WebPages/PortalMP.Master" AutoEventWireup="true" CodeBehind="PromotersDashboard.aspx.cs" Inherits="PromotersPortalApp.Views.WebPages.PromotersDashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../StyleSheets/Dashboard.css" rel="stylesheet" />
    <script>
        let movieCount = <%=_movieCount%>;
        let averageRating = <%=_avgRate%>;
        let rank = <%=_rank%>;
        let startRank = <%=_startRank%>;
    </script>

    <script src="../Scripts/DashboardStats.js" defer="defer"></script>
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:PlaceHolder runat="server" ID="GuestView">
        <div class="container">
            <h1>Welcome, Company Promoter!</h1>
            <br />
            <h2>Manage movies of your company with ease</h2>
            <a href="PromotersLogin.aspx" class="btn">Login to Your Dashboard</a>
        
            <div class="footer">
                <p>&copy; 2025 Company Management Division | <a href="/terms">Terms of Service</a></p>
            </div>
        </div>
    </asp:PlaceHolder>



    <asp:PlaceHolder runat="server" ID="PromoterView">
        <div class="container">
            <h1>Company Dashboard</h1>
            <br />
            <h2>Here are some statistics just for you</h2>
            <div class="stats">
                <div class="numeric-stats">
                    <div class="stat-card">
                        <span class="stat-title">Your Company Has:</span>
                        <span class="stat-value"><span runat="server" id="MovieCount" ClientIDMode="Static"></span> <i class="fa-solid fa-film"></i></span>
                    </div>
                    <div class="stat-card">
                        <span class="stat-title">The Average Rating Is:</span>
                        <span class="stat-value"><span runat="server" id="AverageRate" ClientIDMode="Static"></span> <i class="fa-solid fa-star"></i></span>
                    </div>
                    <div class="stat-card">
                        <span class="stat-title">Your Global Rank Is:</span>
                        <span class="stat-value"><span runat="server" id="Rank" ClientIDMode="Static"></span> <i class="fa-solid fa-medal"></i></span>
                    </div>
                </div>

                <div class="movie-stats">
                    <h3>Top preforming movies:</h3>
                    <div class="movie-grid">
                        <asp:Repeater ID="MoviesRepeater" runat="server">
                            <ItemTemplate>
                                    <div class="movie-card">
                                        <a href="https://localhost:44328/Views/WebPages/Movie.aspx?movieId=<%#Eval("TMDbID") %>" target="_blank">
                                            <div class="movie-img">
                                                <img class="movie-poster" src="<%# Eval("PosterPath") %>" />
                                            </div>
                                        </a>
                                        
                                        <div class="movie-info">
                                            <div class="upper-info">
                                                <span><%# Eval("EntityName") %> - <%# DateTime.Parse(Eval("ReleaseDate").ToString()).ToString("yyyy") %></span>
                                            </div>
                                            <div class="horizontal-separator"></div>
                                            <div class="lower-info">
                                                <span>ID: <%# Eval("TMDbID") %></span>
                                                <div class="vertical-separator"></div>
                                                <span>Rating: <%# Math.Round(double.Parse(Eval("AverageRating").ToString()), 1)  %></span>
                                            </div>                               
                                        </div>

                                    </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>
        
            <div class="footer">
                <p>&copy; 2025 Company Management Division | <a href="/terms">Terms of Service</a></p>
            </div>
        </div>
    </asp:PlaceHolder>

</asp:Content>
