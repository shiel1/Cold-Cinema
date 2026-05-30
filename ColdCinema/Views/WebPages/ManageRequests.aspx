<%@ Page Title="Manage Requests" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="ManageRequests.aspx.cs" Inherits="ColdCinema.Views.WebPages.ManageRequests" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- DataTables CSS -->
    <link rel="stylesheet" href="https://cdn.datatables.net/2.1.6/css/dataTables.dataTables.min.css">   

    <!-- jQuery and DataTables JS -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.datatables.net/2.1.6/js/dataTables.min.js" defer="defer"></script>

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
    <link href="../StyleSheets/ChatBox.css" rel="stylesheet" />
    <link href="../StyleSheets/Signup.css" rel="stylesheet" />
    <link href="../StyleSheets/ContainersAndForms.css" rel="stylesheet" />
    <script src="../Scripts/ManageRequests.js" defer="defer"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
    <div class="requests-container">
        <h1>Manage Support Requests In Cold Cinema</h1>


        <form id="form1" runat="server" method="post">
            

            <div class="dt-buttons" style="transform: translateY(31.2px); position: fixed; z-index:3; margin-left: 0px;">
                <button class="dt-button" type="button" id="inspectBtn" runat="server" onserverclick="Inspect_ServerClick" ClientIDMode="static"><span>Inspect</span></button>
            </div>


            <table id="requestsTable" class="display">
                <thead>
                    <tr>
                        <th>Request ID</th>
                        <th>User ID</th>
                        <th>Title</th>
                        <th>Author</th>
                        <th>Post Date</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="requestsTableDataRepeater" runat="server">
                        <ItemTemplate>
                            <tr data-RequestID='<%# Eval("Id") %>'>
                                <td><%# Eval("Id") %></td>
                                <td><%# Eval("UserId") %>L</td>
                                <td><%# Eval("Title") %></td>
                                <td><%# Eval("Author") %></td>
                                <td><%# Eval("OpenDate") %></td>
                                <td><%# Eval("Status") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>



            <!-- Hidden fields for storing selected request's data -->
            <asp:HiddenField ID="hiddenRequestIDField" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hiddenUserIDField" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hiddenUsernameField" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hiddenRequestTitleField" runat="server" ClientIDMode="Static" />
            <asp:HiddenField ID="hiddenRequestStatusField" runat="server" ClientIDMode="Static" />

            <br />



            <!-- Display Messages -->
            <div style="display: flex; flex-direction: column-reverse;">
                <asp:Label ID="closeSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
                <asp:Label ID="closeFail" runat="server" ForeColor="#caa4ff" Visible="False" />
                <asp:Label ID="deleteSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
                <asp:Label ID="deleteFail" runat="server" ForeColor="#caa4ff" Visible="False" />
                <asp:Label ID="openSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
                <asp:Label ID="openFail" runat="server" ForeColor="#caa4ff" Visible="False" />
            </div>



            <!-- Reply Pop-up -->
            <div id="replyModal" class="modal" runat="server" ClientIDMode="static">
                <div class="modal-content">
                    <h2><i id="closeReplyModal" class="fa-regular fa-circle-xmark"></i> Reply to a request:</h2>

                    
                    <div class="form-group">
                        <!-- Display RequestID -->
                        <label for="RequestIDLabel">Request ID:</label>
                        <label id="RequestIDLabel" runat="server" class="form-control"></label>
                    </div>


                    <div class="form-group">
                        <!-- Display UserID -->
                        <label for="UserIDLabel">User ID:</label>
                        <label id="UserIDLabel" runat="server" class="form-control"></label>
                    </div>


                    <div class="form-group">
                        <!-- Display Username -->
                        <label for="UsernameLabel">Username:</label>
                        <label id="UsernameLabel" runat="server" class="form-control"></label>
                    </div>


                    <!-- Display Title -->
                    <div class="form-group">
                        <label for="RequestTitleLabel">Title:</label>
                        <label id="RequestTitleLabel" runat="server" class="form-control"></label>
                    </div>

                    

                    <!-- Display All Messages And Reply -->
                    <div class="chatBox">
                        <div class="msgHistory">
                            <asp:Repeater ID="repliesListRepeater" runat="server">
                                <ItemTemplate>
                                    <div class="message">
                                        <span class="timestamp">[<%#Eval("Timestamp") %>] - <%#Eval("Author") %></span>
                                        <span class="msgContent"><%#Eval("Content") %></span>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                        
                        <!-- New Reply Section -->
                        <div class="newReply">
                            <asp:TextBox ID="ReplyTextBox" runat="server" CssClass="form-control rply-txt" placeholder="Type your message here..."></asp:TextBox>
                            <asp:RegularExpressionValidator ID="replyValidator" runat="server"
                                ControlToValidate="ReplyTextBox"
                                ValidationExpression="^(.|\n){1,5000}$"
                                ErrorMessage="Your message is limited to 5000 characters and cannot be empty."
                                ForeColor="#caa4ff" Display="Dynamic" />
                            <asp:Label ID="emptyReplyError" runat="server" ForeColor="#caa4ff" Visible="False" />
                            <div class="send-reply-div"><asp:Button ID="sendReply" runat="server" Class="send-reply-btn" OnClick="SendReply_Click" /></div>
                        </div>

                        <asp:Label ID="errorReplyMessage" runat="server" ForeColor="#caa4ff" Visible="False" />
                    </div>



                    <div class="buttonOuterDiv">
                        <!-- Close Request Button -->
                        <asp:Button ID="closeRequest" runat="server" Class="btn-primary-negative" Text="Close Request" OnClick="CloseRequest_Click" ClientIDMode="Static" />

                        <!-- Open Request Button (hidden) -->
                        <asp:Button ID="openRequest" runat="server" Class="hidden-btn" OnClick="OpenRequest_Click" ClientIDMode="Static" />
                    </div>
                </div>
            </div>
    





            <!-- Delete Pop-up (JS will trigger this when Delete button is clicked) -->
            <div id="deleteModal" class="modal">
                <div class="modal-content">
                    <h2><i id="closeDeleteModal" class="fa-regular fa-circle-xmark"></i> Deleting a request:</h2>

                    <label>Are you sure you want to delete this request?</label>
                   
                    <!-- Display RequestID -->
                    <div class="form-group">
                        <label for="DeleteRequestIDLabel">Request ID:</label>
                        <label id="DeleteRequestIDLabel" class="form-control"></label>
                    </div>

                    <!-- Display UserID -->
                    <div class="form-group">
                        <label for="DeleteUserIDLabel">User ID:</label>
                        <label id="DeleteUserIDLabel" class="form-control"></label>
                    </div>
               
                    <!-- Display Username (Author) -->
                    <div class="form-group">
                        <label for="DeleteRequestUsernameLabel">Username:</label>
                        <label id="DeleteRequestUsernameLabel" class="form-control"></label>
                    </div>

                    <!-- Display Title -->
                    <div class="form-group">
                        <label for="DeleteRequestTitleLabel">Title:</label>
                        <label id="DeleteRequestTitleLabel" class="form-control"></label>
                    </div>

                    
                    <div class="buttonOuterDiv">
                        <!-- Cancel Button -->
                        <button type="button" class="btn-primary-neutral" id="cancelDeleting">Cancel</button>

                        <!-- Delete Button -->
                        <asp:Button ID="deleteRequest" runat="server" CssClass="btn-primary-negative" Text="Delete" OnClick="DeleteRequest_Click" />

                    </div>
                </div>
            </div>








        </form>
    </div>
</asp:Content>
