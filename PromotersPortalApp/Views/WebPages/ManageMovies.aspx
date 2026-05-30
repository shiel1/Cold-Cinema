<%@ Page Title="Manage Movies" Language="C#" MasterPageFile="~/Views/WebPages/PortalMP.Master" AutoEventWireup="true" CodeBehind="ManageMovies.aspx.cs" Inherits="PromotersPortalApp.Views.WebPages.ManageMovies" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../StyleSheets/ManageMovies.css" rel="stylesheet" />
    <link href="../StyleSheets/SearchSystem.css" rel="stylesheet" />
</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="movies-container">
    <h1 class="big-title">Manage Movies</h1>

    <div class="header-display">
        <!-- Display company information -->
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
        
        <div class="new-movie">
            <h3>Add a new movie:</h3>
            <asp:Button UseSubmitBehavior="false" ID="newMovie" runat="server" Text="Add New Movie" CssClass="new-movie-btn" OnClick="NewMovie_Click" />
        </div>
    </div>



    <!-- Display all movies in a grid -->
    <div class="company-movies">
        <h2>Manage Movies:</h2>

        <div class="movie-grid-box">

            <div class="search-bar">
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search for movies..." CssClass="search-input" autocomplete="off"></asp:TextBox>
                <button id="SearchBTN" runat="server" class="search-button" onserverclick="BtnSearch_Click"><i class="fa fa-search"></i></button>
                <button ID="btnClear" runat="server" class="clear-button" onserverclick="BtnClear_Click"><i class="fa-solid fa-folder-tree"></i><span class="white-space"></span>clear</button>
            </div>


            <div class="movie-grid">
                <asp:Repeater ID="MoviesRepeater" runat="server">
                    <ItemTemplate>
                        <div class="movie-card">
                            <div class="upper-card">
                                <div class="movie-img">
                                    <img class="movie-poster" src="<%# Eval("PosterPath") %>" />
                                </div>
                                <div class="movie-info">
                                    <div class="upper-info">
                                        <span><%# Eval("EntityName") %> - <%# DateTime.Parse(Eval("ReleaseDate").ToString()).ToString("yyyy") %></span>
                                    </div>
                                    <div class="horizontal-separator"></div>
                                    <div class="lower-info">
                                        <span>ID: <%# Eval("TMDbID") %></span>
                                        <div class="vertical-separator"></div>
                                        <span><%# Math.Round(double.Parse(Eval("AverageRating").ToString()), 1) %> <i class="fa-solid fa-star"></i></span>
                                    </div>                               
                                </div>
                            </div>
                            <div class="lower-card">
                                <div class="movie-buttons">
                                    <asp:Button runat="server" CommandArgument='<%# Eval("TMDbID") %>'
                                        CssClass="more-btn" Text="More" OnCommand="MoreInfo_Command" OnClientClick="target ='_blank';" />
                                    <asp:Button runat="server" CommandArgument='<%# (Eval("TMDbID") + "__" + Eval("PosterPath") + "__" + Eval("EntityName"))%>'
                                        CssClass="delete-btn" Text="Delete" OnCommand="DeleteMovie_Command" />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <div id="deleteDiv" class="delete-div" runat="server">
                    <div class="delete-items upper-info movie-img">
                        <img id="deleteImage" class="movie-poster" runat="server" src="#" />
                        <span id="deleteTitle" runat="server"></span>
                    </div>
                    <div class="delete-buttons">
                        <asp:Button runat="server" ID="ConfirmDelete" CssClass="delete-confirm-btn" Text="Confirm" OnClick="ConfirmDelete_Click" />
                        <asp:Button runat="server" ID="CancelDelete" CssClass="delete-cancel-btn" Text="Cancel" OnClick="CancelDelete_Click" />
                    </div>
                    <asp:HiddenField ID="hiddenTMDbIDField" runat="server" />
                </div>
            </div>
        </div>
    </div>



    <!-- Display Messages -->
    <div style="display: flex; flex-direction: column-reverse;">
        <asp:Label ID="deleteSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
        <asp:Label ID="deleteFail" runat="server" ForeColor="#caa4ff" Visible="False" />
    </div>
</div>
</asp:Content>
