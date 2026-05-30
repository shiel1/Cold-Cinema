<%@ Page Title="Theater Schedule" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="SchedulerManager.aspx.cs" Inherits="ColdCinema.Views.WebPages.SchedulerManager" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../StyleSheets/SchedulerManagerStyle.css" rel="stylesheet" />
    <script src="../Scripts/SchedulerDragHandler.js"></script>
    <script src="../Scripts/SchedulerRemovalListeners.js"></script>
    <script src="../Scripts/SchedulerMovieFiltering.js"></script>
    <script src="../Scripts/AutoScrollBehavior.js"></script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <form id="form1" runat="server">
    <div class="container">
      <h1>Movie Timetable</h1>

      <!-- step 1: select theater -->
      <div class="form-group">
        <label for="theaterSelect">Choose Theater:</label>
        <asp:DropDownList ID="theaterSelect" runat="server" DataTextField="TheaterName" DataValueField="TheaterID" />
        <asp:Button ID="SelectTheaterBtn" runat="server" Text="select theater" OnClick="SelectTheater_Click" />
      </div>

      <!-- step 2: display halls in the selected theater -->
      <asp:Panel ID="HallPanel" runat="server" Visible="false">
        <div class="form-group">
          <label>Choose Hall:</label>
          <asp:RadioButtonList ID="HallRadioList" runat="server" RepeatDirection="Horizontal"></asp:RadioButtonList>
          <asp:Button ID="SelectHallBtn" runat="server" Text="select hall" OnClick="SelectHall_Click" />
        </div>
      </asp:Panel>


<div class="table-bank-div">

      <!-- step 3: timetable logbook -->
      <asp:Panel ID="TimetablePanel" runat="server" Visible="false">
        <h2>Timetable for selected hall:</h2>
        <!-- timetable grid will be rendered here -->
        <asp:Literal ID="TimetableLiteral" runat="server"></asp:Literal>
      </asp:Panel>

      <!-- step 4: movie bank -->
      <asp:Panel ID="MovieBankPanel" runat="server" Visible="false">
        <h2>Available movies:</h2>
        <div class="schedule-movie-search">
            <input type="text" id="movieSearchBox" class="input-field" placeholder="Search movies..." onkeyup="applyCombinedFilters()">
        </div>

        <div class="movie-length-filter">
            <label for="minRuntime">Min Runtime: <span id="minRuntimeLabel">0</span> min</label>
            <input type="range" id="minRuntime" ... onchange="applyCombinedFilters()" min="0" max="300" value="0">

            <label for="maxRuntime">Max Runtime: <span id="maxRuntimeLabel">300</span> min</label>
            <input type="range" id="maxRuntime" ... onchange="applyCombinedFilters()" min="0" max="300" value="300">
        </div>

        <div class="movie-bank">
          <asp:Repeater ID="MovieRepeater" runat="server">
            <ItemTemplate>
                <div class="movie-card" draggable="true" data-title="<%# Eval("EntityName").ToString() %>" data-runtime="<%# int.Parse(Eval("Runtime").ToString()) %>" ondragstart="initScroll(event, '<%# Eval("TMDbID") %>'); dragStart(event, '<%# Eval("TMDbID") %>', <%# int.Parse(Eval("Runtime").ToString()) %>, '<%#Eval("PosterPath") %>', '<%# Eval("EntityName").ToString() %>')">
                    <div class="movie-drag-poster"><img src="<%#Eval("PosterPath") %>" class="movie-poster-img"/></div>
                    <div class="movie-info"><span class="movie-title"><%# Eval("EntityName").ToString() %></span> <span class="movie-runtime">(<%# int.Parse(Eval("Runtime").ToString()) %> min)</span></div>
                </div>
            </ItemTemplate>
          </asp:Repeater>
        </div>
      </asp:Panel>
</div>
      <!-- hidden field to hold scheduling data (in json) -->
      <input type="hidden" id="scheduleData" runat="server" ClientIDMode="Static" />

      <!-- final save -->
      <asp:Button ID="SaveConfigurationBtn" runat="server" Text="save configuration" OnClick="SaveConfiguration_Click" />
      <asp:Label ID="StatusLabel" runat="server" ForeColor="green" />
    </div>
  </form>
</asp:Content>
