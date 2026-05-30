<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LandingPage.aspx.cs" Inherits="ColdCinema.Views.WebPages.LandingPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <title>Welcome to Cold Cinema!</title>
    <link href="../StyleSheets/HeroSection.css" rel="stylesheet" />
    <link rel="icon" type="image/x-icon" href="../Images/SourceLibrary/ColdCinemaLogoWhite.png" />
</head>
<body style="margin: 0px;">
    <!-- Hero Section -->
    <div class="hero-background">
       <span></span>
       <span></span>
       <span></span>
       <span></span>
       <span></span>
       <span></span>
       <span></span>
       <span></span>
    </div>
    <header class="hero">
        <div class="hero-upper">
            <div class="hero-right-content">
                <h1 class="hero-title">COLD CINEMA</h1>
                <h2 class="hero-subtitle">Get tickets to the COLDEST movies, explore new movies, rate, and don't forget to buy popcorn!</h2>
            </div>
            <div class="hero-left-content">
                <img src="../Images/SourceLibrary/ColdCinemaFullLogoWhite.png" class="hero-icon" alt="Cold Cinema Logo" />
            </div>
        </div>
        <div class="hero-lower">
            <a href="HomePage.aspx" class="hero-btn-link" style="text-decoration: none;">
                <button type="button" class="hero-btn">
                    <strong>START</strong>
                        <div id="container-stars">
                        <div id="stars"></div>
                    </div>
                    <div id="glow">
                        <div class="hero-circle"></div>
                        <div class="hero-circle"></div>
                    </div>
                </button>
            </a>
        </div>
    </header>
</body>
</html>
