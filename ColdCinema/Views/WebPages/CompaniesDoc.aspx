<%@ Page Title="Companies" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="CompaniesDoc.aspx.cs" Inherits="ColdCinema.Views.WebPages.CompaniesDoc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../StyleSheets/CompaniesDoc.css" rel="stylesheet" />
    <script src="../Scripts/CompaniesDoc.js"></script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="companies-container">
        <h1>Companies In Cold Cinema</h1>
        <asp:Repeater ID="rptCompanies" runat="server">
            <HeaderTemplate>
                <div class="companies-list">
            </HeaderTemplate>
    
            <ItemTemplate>
                <div class="company-item">
                    <div class="company-header">
                        <span class="toggle-icon" onclick="toggleMovies(this)"><i class="fa-solid fa-plus fa-lg"></i></span>
                        <span class="company-name"><%# Eval("CompanyName") %>  <span class="company-movies-count">(<%# Eval("Movies.Count") %>)</span></span>
                    </div>
            
                    <!-- Nested Repeater for Movies -->
                    <div class="company-movies-list">
                        <asp:Repeater ID="rptMovies" runat="server" DataSource='<%# Eval("Movies") %>'>
                            <ItemTemplate>
                                <div class="movie-item">
                                    <img src="<%# Eval("PosterPath") %>" class="company-movie-poster"/>
                                    <span class="company-movie-name"><%# Eval("EntityName") %></span>
                                    <a class="company-movie-link" href="Movie.aspx?movieId=<%# Eval("TMDbID") %>">More</a>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </ItemTemplate>

            <FooterTemplate>
                </div> <!-- End companies-list -->
            </FooterTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
