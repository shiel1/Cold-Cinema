<%@ Page Title="Manage Users" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="ColdCinema.Views.WebPages.ManageUsers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- DataTables CSS -->
    <link rel="stylesheet" href="https://cdn.datatables.net/2.1.6/css/dataTables.dataTables.min.css">   

    <!-- jQuery and DataTables JS -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.datatables.net/2.1.6/js/dataTables.min.js" defer="defer"></script>

    <!-- ColReorder For DataTables -->
    <link rel="stylesheet" href="https://cdn.datatables.net/colreorder/2.0.4/css/colReorder.dataTables.min.css">   
    <script src="https://cdn.datatables.net/colreorder/2.0.4/js/dataTables.colReorder.min.js" defer="defer"></script>

    <!-- Select For DataTables -->
    <link rel="stylesheet" href="https://cdn.datatables.net/select/2.1.0/css/select.dataTables.min.css">   
    <script src="https://cdn.datatables.net/select/2.1.0/js/dataTables.select.min.js" defer="defer"></script>

    <!-- Buttons For DataTables -->
    <link rel="stylesheet" href="https://cdn.datatables.net/buttons/3.1.2/css/buttons.dataTables.min.css">   
    <script src="https://cdn.datatables.net/buttons/3.1.2/js/dataTables.buttons.min.js" defer="defer"></script>
    <script src="https://cdn.datatables.net/buttons/3.1.2/js/buttons.html5.min.js" defer="defer"></script>
    <script src="../Scripts/jszip.min.js" defer="defer"></script>

    <!-- Page CSS and JS -->
    <link href="../StyleSheets/DataTablesCustoms.css" rel="stylesheet" />
    <link href="../StyleSheets/ModalPopUp.css" rel="stylesheet" />
    <link href="../StyleSheets/Signup.css" rel="stylesheet" />
    <link href="../StyleSheets/ContainersAndForms.css" rel="stylesheet" />
    <script src="../Scripts/ManageUsers.js" defer="defer"></script>

    <style>
        .dt-buttons {
            margin-left: 0px;
        }
    </style>

    <!-- Button Post Back Patch -->
    <script src="../Scripts/PostBackPatch.js"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="admin-container">
        <h1>Manage Users In Cold Cinema</h1>


        <form id="form1" runat="server" method="post">

            <!-- Table Structure:
            <div id="tableTop">
                {length changing input control}
                {Buttons}
                {filtering input}
            </div>
            <div id="tableBody">
                {processing display element}
                {table}
            </div>
            <div id="tableBottom">
                {Table information summary}
                {pagination control}
            </div>
            -->
            
            <table id="usersTable" class="display">
                <thead>
                    <tr>
                        <th>User ID</th>
                        <th>Username</th>
                        <th>Password</th>
                        <th>Email</th>
                        <th>City</th>
                        <th>Role ID</th>
                        <th>Registration Date</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="usersTableDataRepeater" runat="server">
                        <ItemTemplate>
                            <tr data-userID='<%# Eval("fldUserID") %>'>
                                <td><%# Eval("fldUserID") %>L</td>
                                <td><%# Eval("fldUsername") %></td>
                                <td><%# HidePasswordByRoleID(Eval("fldRoleID").ToString(), Eval("fldPassword").ToString()) %></td>
                                <td><%# Eval("fldEmail") %></td>
                                <td><%# Eval("fldCity") %></td>
                                <td><%# ConvertRoleID(Eval("fldRoleID").ToString()) %></td>
                                <td><%#Eval("fldRegistrationDate") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>

            <!-- Hidden field for storing selected username -->
            <asp:HiddenField ID="hiddenUserIDField" runat="server" ClientIDMode="Static" />

                <br />

            <!-- Display Messages -->
            <asp:Label ID="successEditMessage" runat="server" ForeColor="#00ffb7" Visible="False" />
            <asp:Label ID="errorEditMessage" runat="server" ForeColor="#caa4ff" Visible="False" />
            <asp:Label ID="deleteSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
            <asp:Label ID="deleteFail" runat="server" ForeColor="#caa4ff" Visible="False" />








            <!-- Edit Pop-up (JS will trigger this when Edit button is clicked) -->
            <div id="editModal" class="modal">
                <div class="modal-content">            
                    <h2><i id="closeEditModal" class="fa-regular fa-circle-xmark"></i> Editing User</h2>

                    <!-- Display UserID -->
                    <div class="form-group">
                        <label for="UserIDLabel">UserID:</label>
                        <label id="UserIDLabel" class="form-control"></label>
                    </div>

                    <!-- Display and Edit Username -->
                    <div class="form-group">
                        <label for="UsernameTextBox">Username:  <label id="UsernameLabel" class="form-control"></label></label>
                        <asp:TextBox ID="UsernameTextBox" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="usernameValidator1" runat="server"
                            ControlToValidate="UsernameTextBox" 
                            ValidationExpression="^[a-zA-Z0-9_]{2,16}$"
                            ErrorMessage="Username must be 2-16 characters long and can include letters, numbers, and underscores only."
                            ForeColor="#caa4ff" Display="Dynamic" />
                    </div>

                    <!-- Display and Edit Password -->
                    <div class="form-group">
                        <label for="PasswordTextBox">Password:  <label id="PasswordLabel" class="form-control"></label></label>           
                        <asp:TextBox ID="PasswordTextBox" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="passwordValidator" runat="server"
                            ControlToValidate="PasswordTextBox" 
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d!@#$%^&]{8,}$"
                            ErrorMessage="Password must be at least 8 characters long, include at least one letter and one number."
                            ForeColor="#caa4ff" Display="Dynamic" />
                    </div>

                    <!-- Display and Edit Email -->
                    <div class="form-group">
                        <label for="EmailTextBox">Email:  <label id="EmailLabel" class="form-control"></label></label>            
                        <asp:TextBox ID="EmailTextBox" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="emailValidator" runat="server"
                            ControlToValidate="EmailTextBox" 
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Please enter a valid email address."
                            ForeColor="#caa4ff" Display="Dynamic" />
                    </div>

                    <!-- Display and Edit City -->
                    <div class="form-group">
                        <label for="settlementDropdown">Settlement:  <label id="CurrentSettlementLabel" class="form-control"></label></label>
                        <select name="settlementDropDown" id="settlementDropDown">
                            <option value="NOT SELECTED" selected="selected">-- Select a settlement --</option>
                            <option id="settlementDropDownParam" ></option>
                            <asp:Repeater ID="SettlementRepeater" runat="server">
                                <ItemTemplate>
                                    <option value='<%# Eval("SettlementName") %> - <%# Eval("DistrictName") %>'><%# Eval("SettlementName") %></option>
                                </ItemTemplate>
                            </asp:Repeater>
                        </select>
                    </div>

                    <!-- Display and Edit Role Name -->
                    <div class="form-group">
                        <label for="RoleNameLabel">Role:</label>
                        <label id="RoleNameLabel" class="form-control"></label>           
                        <asp:DropDownList ID="RoleIdDropdown" ClientIDMode="Static" runat="server">
                            <asp:ListItem id="RoleIdDropdownParam"></asp:ListItem>
                            <asp:ListItem Text="2 - Registered" Value="2"></asp:ListItem>
                            <asp:ListItem Text="3 - Company Promoter" Value="3"></asp:ListItem>
                            <asp:ListItem Text="4 - Support Team" Value="4"></asp:ListItem>
                            <asp:ListItem Text="5 - Theater Manager" Value="5"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="buttonOuterDiv">
                        <!-- Discard Button -->
                        <button type="button" class="btn-primary-neutral" id="discardChanges">Discard</button>

                        <!-- Save Button -->
                        <asp:Button ID="saveChanges" runat="server" Class="btn-primary-confirm" Text="Save Changes" OnClick="SaveChanges_Click" />

                    </div>
                </div>
            </div>
    







            <!-- Delete Pop-up (JS will trigger this when Delete button is clicked) -->
            <div id="deleteModal" class="modal">
                <div class="modal-content">
                    <h2><i id="closeDeleteModal" class="fa-regular fa-circle-xmark"></i> Deleting User</h2>
                    <!-- Display Username -->

                    <label>Are you sure you want to delete this user?</label>
                   
                    <div class="form-group">
                        <label for="DeleteUserIDLabel">UserID:</label>
                        <label id="DeleteUserIDLabel" class="form-control"></label>
                    </div>


                    <div class="form-group">
                        <label for="DeleteUsernameLabel">Username:</label>
                        <label id="DeleteUsernameLabel" class="form-control"></label>
                    </div>


                    <div class="form-group">
                        <label for="DeleteEmailLabel">Email:</label>
                        <label id="DeleteEmailLabel" class="form-control"></label>
                    </div>

                    <div class="buttonOuterDiv">
                        <!-- Cancel Button -->
                        <button type="button" class="btn-primary-neutral" id="cancelDeleting">Cancel</button>

                        <!-- Delete Button -->
                        <asp:Button ID="deleteUser" runat="server" CssClass="btn-primary-negative" Text="Delete" OnClientClick="triggerDeleteUserPostBack();" />

                    </div>
                </div>
            </div>
        </form>
    </div>
</asp:Content>
