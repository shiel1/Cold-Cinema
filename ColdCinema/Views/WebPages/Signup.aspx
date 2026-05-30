<%@ Page Title="Sign Up" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="ColdCinema.Views.WebPages.Signup" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Page CSS -->
    <link href="../StyleSheets/Signup.css" rel="stylesheet" />
    <link href="../StyleSheets/TogglePassword.css" rel="stylesheet" />

    <!-- Page JavaScript -->
    <script src="../Scripts/TogglePassword.js"></script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const element = document.getElementById('settlementDropDown');
            if (element) {
                new Choices(element, { searchEnabled: true });
            }
        });
    </script>

</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="signup-container" style="margin: 28.5px auto;">
        <h2>Sign Up To Cold Cinema</h2>
        
        <form id="signupForm" runat="server">
            <div class="form-group">
                <label for="UsernameTextBox">Username:</label>
                <asp:TextBox ID="UsernameTextBox" runat="server" CssClass="form-control" required="required"></asp:TextBox>
                <asp:RegularExpressionValidator ID="usernameValidator" runat="server"
                    ControlToValidate="UsernameTextBox" 
                    ValidationExpression="^[a-zA-Z0-9_]{2,16}$"
                    ErrorMessage="Username must be 2-16 characters long and can include letters, numbers, and underscores only."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label for="PasswordTextBox">Password:</label>               
                <div style="display:flex; align-items:center;">
                    <div style=" width: 100%;"><asp:TextBox ID="PasswordTextBox" runat="server" TextMode="Password" CssClass="form-control" required="required"></asp:TextBox></div>
                    <div class="togglePasswordDiv"><!-- Button For Toggling Password Visibility --></div>
                </div>
                <asp:RegularExpressionValidator ID="passwordValidator" runat="server"
                    ControlToValidate="PasswordTextBox" 
                    ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d!@#$%^&]{8,}$"
                    ErrorMessage="Password must be at least 8 characters long, include at least one letter and one number."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label for="EmailTextBox">Email:</label>
                <asp:TextBox ID="EmailTextBox" runat="server" CssClass="form-control" required="required"></asp:TextBox>
                <asp:RegularExpressionValidator ID="emailValidator" runat="server"
                    ControlToValidate="EmailTextBox" 
                    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                    ErrorMessage="Please enter a valid email address."
                    ForeColor="#caa4ff" Display="Dynamic" />
            </div>
            
            <div class="form-group">
                <label for="settlementDropDown">Settlement: (optional)</label>
                <select name="settlementDropDown" id="settlementDropDown">
                    <option value="NOT SELECTED" selected="selected">-- Select a settlement --</option>
                    <asp:Repeater ID="SettlementRepeater" runat="server">
                        <ItemTemplate>
                            <option value='<%# Eval("SettlementName") %> = <%# Eval("DistrictName") %>'><%# Eval("SettlementName") %></option>
                        </ItemTemplate>
                    </asp:Repeater>
                </select>
            </div>


            <div class="buttonOuterDiv">
            <div class="buttonDiv"><asp:Button ID="SubmitButton" runat="server" Text="Sign Up" OnClick="SubmitButton_Click" CssClass="btn btn-primary"/></div>        
            </div>


            <asp:Label ID="errorMessage" runat="server" ForeColor="#caa4ff" Visible="False"></asp:Label>
        </form>
    </div>
</asp:Content>
