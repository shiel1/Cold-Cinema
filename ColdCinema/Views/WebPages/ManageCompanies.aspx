<%@ Page Title="Manage Companies" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="ManageCompanies.aspx.cs" Inherits="ColdCinema.Views.WebPages.ManageCompanies" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="../StyleSheets/ManageCompanies.css" rel="stylesheet" />

    <!-- jQuery & Username/UserID switch -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="../Scripts/ManageCompanies.js" defer="defer"></script>

</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<form runat="server" id="ManageCompaniesForm"> 
    <div class="page-container">
        <h2>Manage Companies</h2>
        <div class="add-company-div">
            <h3>Add Company:</h3>
            <div class="new-company-fields">
                <asp:TextBox ID="NameTextBox" runat="server" Placeholder="Company Name" CssClass="input-field" autocomplete="off" />
                <asp:RegularExpressionValidator ID="nameValidator" runat="server"
                    ControlToValidate="NameTextBox" 
                    ValidationExpression="^[a-zA-Z0-9_:,. ]{2,32}$"
                    ErrorMessage="Company Name must be 2-32 characters long and cannot contain special symbols."
                    ForeColor="#caa4ff" Display="Dynamic" />
                <div class="search-system">
                    <div class="search-bar">
                        <asp:TextBox ID="txtSearch" runat="server" placeholder="Search for users..." CssClass="search-input" autocomplete="off"></asp:TextBox>
                        <button id="SearchBTN" runat="server" class="search-button" onserverclick="BtnSearch_Click"><i class="fa fa-search"></i></button>
                        <button ID="btnClear" runat="server" class="clear-button" onserverclick="BtnClear_Click"><i class="fa-solid fa-folder-tree"></i><span class="white-space"></span>clear</button>
                    </div>
                    <h4>Search Results:</h4>
                    <div class="search-results">
                        <asp:Repeater runat="server" ID="SearchResultsRepeater">
                            <ItemTemplate>
                                <div class="search-result">
                                    <span class="field">ID: <%#Eval("UserID") %></span>
                                    <div class="vertical-seperator"></div>
                                    <span class="field">Name: <%#Eval("Username") %></span>
                                    <div class="vertical-seperator"></div>
                                    <span class="field email-field">Email: <%#Eval("Email") %></span>
                                    <div class="vertical-seperator"></div>
                                    <span class="field date-field"><%#Eval("RegistrationDate") %></span>
                                    <div class="vertical-seperator"></div>
                                    <asp:Button runat="server" CommandArgument='<%# Eval("UserID") %>' 
                                        CssClass="select-user-btn" Text="Select" OnCommand="SelectUser_Command" />
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <span class="output-field">Selected User ID: <label id="SelectedUserLabel" runat="server"></label></span>
            </div>
            <asp:Button ID="SaveCompany" runat="server" CssClass="save-btn" Text="Save Company" OnClick="SaveCompany_Click" />
            <asp:Label ID="successMessage" runat="server" ForeColor="#00ffb7" CssClass="message" Visible="False"></asp:Label>
            <asp:Label ID="errorMessage" runat="server" ForeColor="#caa4ff" CssClass="message" Visible="False"></asp:Label>
            <asp:Label ID="userError" runat="server" ForeColor="#caa4ff" CssClass="message" Visible="False"></asp:Label>
            <asp:Label ID="requiredError" runat="server" ForeColor="#caa4ff" CssClass="message" Visible="False"></asp:Label>
        </div>
        <div class="companies-display">
            <h3>All Companies:</h3>
            <div id="confirmDeleteDiv" class="confirm-delete-div" runat="server">
                <asp:Button runat="server" ID="ConfirmDelete" CssClass="confirm-btn" Text="Confirm" OnClick="ConfirmDelete_Click" />
                <asp:Button runat="server" ID="CancelDelete" CssClass="cancel-btn" Text="Cancel" OnClick="CancelDelete_Click" />
            </div>
            <div class="companies-grid">
                <asp:Repeater runat="server" ID="CompaniesRepeater">
                    <ItemTemplate>
                        <div class="company">
                            <span class="field">ID: <%#Eval("CompanyID") %></span>
                            <div class="vertical-seperator"></div>
                            <span class="field"><%#Eval("CompanyName") %></span>
                            <div class="vertical-seperator"></div>
                            <span class="field special-switch">
                                <div class="username-info">User: <%#Eval("User.Username")%></div>
                                <div class="user-id-info">User: <%#Eval("RepresentativeID") %></div>
                            </span>
                            <div class="vertical-seperator"></div>
                            <span class="field short"><%#Eval("MovieCount") %> Movies</span>
                            <div class="vertical-seperator"></div>
                            <asp:Button runat="server" CommandArgument='<%# Eval("CompanyID") %>' 
                                CssClass="delete-company-btn" Text="Delete" OnCommand="DeleteCompany_Command" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:HiddenField ID="hiddenCompanyIDField" runat="server" />
            <asp:Label ID="successDeleteMessage" runat="server" ForeColor="#00ffb7" CssClass="message" Visible="False"></asp:Label>
            <asp:Label ID="failDeleteMessage" runat="server" ForeColor="#caa4ff" CssClass="message" Visible="False"></asp:Label>
        </div>
    </div>
</form>
</asp:Content>
