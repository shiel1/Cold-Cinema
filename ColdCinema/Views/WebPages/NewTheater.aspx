<%@ Page ValidateRequest="false" Title="New Theater" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="NewTheater.aspx.cs" Inherits="ColdCinema.Views.WebPages.NewTheater" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../StyleSheets/SeatDisplay.css" rel="stylesheet" />
    <link href="../StyleSheets/NewTheater.css" rel="stylesheet" />
    <script src="../Scripts/HallManagement.js" defer="defer"></script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
        <div class="new-theater-container">
            <h1 class="page-title">Create New Theater In Cold Cinema</h1>
            
            <!-- Theater Name -->
            <div class="form-group">
                <label for="NewTheaterNameTextBox">Theater Name:</label>
                <asp:TextBox ID="NewTheaterNameTextBox" runat="server" CssClass="form-control name-input"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" id="reqName" controltovalidate="NewTheaterNameTextBox" errormessage="Name is required!" />
                <asp:RegularExpressionValidator ID="NewTheaterNameValidator" runat="server"
                    ControlToValidate="NewTheaterNameTextBox"
                    ValidationExpression="^[a-zA-Z -:()]{2,32}$"
                    ErrorMessage="theater name must be 2-32 letters long."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>

            <!-- Theater Manager -->
            <div class="form-group">
                <label for="NewTheaterManagerTextBox">Theater Nanager:</label>
                
                <div class="search-bar">
                    <asp:TextBox ID="NewTheaterManagerTextBox" runat="server" CssClass="form-control search-input" placeholder="search for users..."></asp:TextBox>

                    <button id="newSearchUser" runat="server" class="search-button" onserverclick="SearchUsers_Click"><i class="fa fa-search"></i></button>
                    <button ID="btnClear" runat="server" class="clear-button" >Clear</button> <%--onserverclick="BtnClear_Click"--%>

                </div>
                <div class="search-results">
                    <asp:Repeater ID="SearchResultsRepeater" runat="server">
                        <ItemTemplate>
                            <div class="user-result">
                                <div class="user-info">
                                    <span class="result-username"><%# Eval("Username") %></span>
                                    <span class="result-email"><%# Eval("Email") %></span>
                                </div>
                                <div class="select-user">
                                    <asp:Button runat="server" CommandArgument='<%# "new@" + Eval("UserID") + "_" + Eval("Username") + "_" + Eval("Email") %>'
                                        CssClass="select-user-btn" Text="Select" OnCommand="SelectNewUser_Command" />
                                </div>
                            </div>
                            
                        </ItemTemplate>
                    </asp:Repeater>



                </div>
                <!-- hidden field to store the selected manager id -->
                <asp:HiddenField ID="SelectedUserId" runat="server" />
                <label id="newSelectedUser" runat="server" CssClass="edit-selected-user"></label>
            </div>
            
            <!-- Location (Bureau) -->
            <div class="form-group">
                <label for="settlementDropdown">Bureau Location:</label>
                <select name="settlementDropDown" id="settlementDropDown" required="required">
                    <option value="NOT SELECTED" disabled="disabled" >-- Select a bureau --</option>
                    <asp:Repeater ID="SettlementRepeater" runat="server">
                        <ItemTemplate>
                            <option value='<%# Eval("DistrictName") %>'><%# Eval("DistrictName") %></option>
                        </ItemTemplate>
                    </asp:Repeater>
                </select>
            </div>
            
            <!-- Theater Photo -->
            <div class="form-group">
                <label for="NewTheaterPhotoUpload">Theater Photo:</label>
                <asp:FileUpload ID="NewTheaterPhotoUpload" runat="server" CssClass="upload-btn" />
                <asp:CustomValidator ID="FileUploadValidator" runat="server" 
                    ControlToValidate="NewTheaterPhotoUpload" 
                    OnServerValidate="ValidateFileUpload"
                    ErrorMessage="please upload a valid image (jpg, jpeg, png, gif)."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>
            
            <!-- halls section -->
            <div class="form-group">
                <label>halls:</label>
                <div id="hallsContainer"></div>
                <button type="button" id="addHallBtn">Add Hall</button>
                <p style="color:#fff">A theater can contain up to 20 halls.</p>
            </div>
            
            <!-- final submit -->
            <asp:Button ID="AddNewTheater" runat="server" CssClass="btn-primary-confirm" Text="Create Theater" OnClick="AddTheater_Click" />
            <asp:Label ID="StatusLabel" runat="server" ForeColor="green" />
      
            <!-- hidden field to store hall count -->
            <input type="hidden" id="hallsCount" runat="server" ClientIDMode="Static" />
        </div>
    </form>
</asp:Content>
