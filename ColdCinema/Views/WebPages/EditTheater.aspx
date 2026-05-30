<%@ Page ValidateRequest="false" Title="Edit Theater" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="EditTheater.aspx.cs" Inherits="ColdCinema.Views.WebPages.EditTheater" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../Scripts/HallManagement.js" defer="defer"></script>
    <link href="../StyleSheets/SeatDisplay.css" rel="stylesheet" />
    <link href="../StyleSheets/ChoicesCustomStyle.css" rel="stylesheet" />
    <link href="../StyleSheets/EditTheaterStyle.css" rel="stylesheet" />


    <script>
        document.addEventListener('DOMContentLoaded', function () {
        const element = document.getElementById('LocationDropDown');
            if (element) {
                new Choices(element, { searchEnabled: true });
            }
        });
    </script>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <form id="form1" runat="server">
    <div class="container">
      <h1 class="page-title">Edit Theater</h1>
      
      <!-- editable theater info -->
      <div class="form-group">
        <label for="TheaterNameTextBox">Theater Name:</label>
        <asp:TextBox ID="TheaterNameTextBox" runat="server" CssClass="form-control"></asp:TextBox>
      </div>
      
      <div class="form-group">
        <label for="LocationDropDown">Bureau Location:</label>
        <asp:DropDownList ID="LocationDropDown" runat="server" CssClass="form-control" ClientIDMode="Static" >
          <asp:ListItem Value="NOT SELECTED">-- select a bureau --</asp:ListItem>
        </asp:DropDownList>
      </div>
      
      <div class="form-group">
        <label>Theater Photo:</label>
        <asp:Image ID="TheaterPhotoImg" runat="server" CssClass="theater-img" /><br /><br />
        <asp:FileUpload ID="TheaterPhotoUpload" runat="server" CssClass="upload-btn" />
        <asp:CustomValidator ID="PhotoValidator" runat="server" 
            ControlToValidate="TheaterPhotoUpload" 
            OnServerValidate="ValidatePhotoUpload"
            ErrorMessage="please upload a valid image (jpg, jpeg, png, gif)."
            ForeColor="#caa4ff" Display="Dynamic" />
      </div>
      
      <asp:Button ID="UpdateTheaterBtn" runat="server" CssClass="btn-primary-confirm" Text="Update Theater" OnClick="UpdateTheater_Click" />
      <br />
      <asp:Label ID="StatusLabel" runat="server" ForeColor="green" />
      
      <hr />
      

        <div class="form-group">
            <h2 style="color: #fff">Add New Hall:</h2>
            <div id="hallsContainer"></div>
            <button type="button" id="addExclusiveHallBtn">Insert Hall</button>
            <asp:Button ID="AddHall" runat="server" CssClass="btn-primary-confirm" Text="Add Hall" OnClick="AddHall_Click" />
            <!-- hidden field to store hall count -->
            <input type="hidden" id="hallsCount" runat="server" ClientIDMode="Static" />
        </div>


      <!-- display non-editable info: halls & seats -->
        <div class="form-group">
            <h2 style="color: #fff">Saved Halls &amp; Seat Layouts</h2>
            <asp:Repeater ID="HallsRepeater" runat="server">
                <ItemTemplate>
                    <div class="hall-display">
                        <div class="hall-layout-readonly">
                            <h3>Hall <%# Eval("Hall.HallNumber") %></h3>
                            <div class="hall-info">
                                <div class="seat-grid-readonly"><%# Eval("SeatGridHtml") %></div>
                                <div class="hall-values"><span style="color: #fff">Total Seats: <%# Eval("Hall.SeatCount") %></span></div>
                            </div>
                        </div>
                        <div class="hall-delete">
                            <asp:Button runat="server" Text="Delete Hall" CssClass="delete-hall-btn" ID="DeleteHall" CommandArgument='<%# Eval("Hall.HallID") %>' OnCommand="DeleteHall_Command" />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
  </form>
</asp:Content>
