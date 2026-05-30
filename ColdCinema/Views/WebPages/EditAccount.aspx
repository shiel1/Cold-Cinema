<%@ Page Title="Edit Account" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="EditAccount.aspx.cs" Inherits="ColdCinema.Views.WebPages.EditAccount" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Page CSS -->
    <link href="../StyleSheets/Signup.css" rel="stylesheet" />

    <!-- Page JavaScript -->
    <script src="../Scripts/EditAccount.js" defer="defer"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="signup-container" style="margin: 76px auto;">
        <h2>Account Page</h2>
    
        <form id="accountForm" runat="server" method="post">

            <!-- Display and Edit Username -->
            <div class="form-group">
                <label for="UsernameTextBox">Username:  <asp:Label ID="UsernameLabel" runat="server" CssClass="form-control" /></label>           
                <asp:TextBox ID="UsernameTextBox" runat="server" CssClass="form-control" style="display: none;" ClientIDMode="Static" ></asp:TextBox>
                <asp:RegularExpressionValidator ID="usernameValidator1" runat="server"
                    ControlToValidate="UsernameTextBox" 
                    ValidationExpression="^[a-zA-Z0-9_]{2,16}$"
                    ErrorMessage="Username must be 2-16 characters long and can include letters, numbers, and underscores only."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>

            <!-- Display and Edit Password -->
            <div class="form-group">
                <label for="PasswordTextBox">Password:  <asp:Label ID="PasswordLabel" runat="server" CssClass="form-control" /></label>           
                <asp:TextBox ID="PasswordTextBox" runat="server" CssClass="form-control" style="display: none;" ClientIDMode="Static" ></asp:TextBox>
                <asp:RegularExpressionValidator ID="passwordValidator" runat="server"
                    ControlToValidate="PasswordTextBox" 
                    ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d!@#$%^&]{8,}$"
                    ErrorMessage="Password must be at least 8 characters long, include at least one letter and one number."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>

            <!-- Display and Edit Email -->
            <div class="form-group">
                <label for="EmailTextBox">Email:  <asp:Label ID="EmailLabel" runat="server" CssClass="form-control" /></label>            
                <asp:TextBox ID="EmailTextBox" runat="server" CssClass="form-control" style="display: none;" ClientIDMode="Static"></asp:TextBox>
                <asp:RegularExpressionValidator ID="emailValidator" runat="server"
                    ControlToValidate="EmailTextBox" 
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="Please enter a valid email address."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>

            <!-- Display and Edit Settlement -->
            <div class="form-group">
                <label for="settlementDropdown">Settlement:  <asp:Label ID="CurrentSettlementLabel" runat="server" CssClass="form-control" /></label>
                <select name="settlementDropDown" id="settlementDropDown" style="display: none;">
                    <option value="NOT SELECTED" <%=defaultSelected %>>-- Select a settlement --</option>
                    <option value="<%=cityValue %>" <%=citySelected %> ><%=GetUserLocation(cityValue) %></option>
                    <asp:Repeater ID="SettlementRepeater" runat="server">
                        <ItemTemplate>
                            <option value='<%# Eval("SettlementName") %> = <%# Eval("DistrictName") %>'><%# Eval("SettlementName") %></option>
                        </ItemTemplate>
                    </asp:Repeater>
                </select>
            </div>

            <!-- Display Role Name -->
            <div class="form-group">
                <label for="RoleNameLabel">Role:</label>
                <asp:Label ID="RoleNameLabel" runat="server" CssClass="form-control" />
            </div>

            <!-- Display Role Description -->
            <div class="form-group">
                <label for="RoleDescriptionLabel">Role Description:</label>
                <asp:Label ID="RoleDescriptionLabel" runat="server" ForeColor="#b0b0b0" />
            </div>




            <!-- Edit Account Button -->
            <div id="editButtonDiv" class="buttonOuterDiv">
                <button type="button" id="editButton" Class="btn-primary" style="display: block;">Edit Account</button>
            </div>

            <!-- Save/Cancel Buttons (hidden by default) -->
            <div id="saveCancelButtons" class="buttonOuterDiv">                
                <asp:Button runat="server" ID="saveButton" Class="btn-primary-confirm" OnClick="SaveChanges_Click" style="display: none;" Text="Save Changes" ClientIDMode="Static" />
                <button type="button" id="cancelButton" class="btn-primary-neutral" style="display: none;">Cancel</button>
            </div>
    
            <br />

            <!-- Delete Button -->
            <asp:Button ID="deleteUser" runat="server" CssClass="btn-primary-negative max-width" Text="Delete Account" OnClick="DeleteUser_Click" OnClientClick="return confirm('Are you sure you want to delete your account?');" />

            <asp:Label ID="errorMessage" runat="server" ForeColor="#caa4ff" Visible="False"></asp:Label>

        </form>
    </div>
</asp:Content>
