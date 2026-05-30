<%@ Page Title="Your Requests" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="SelfRequests.aspx.cs" Inherits="ColdCinema.Views.WebPages.SelfRequests" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- jQuery JavaScript -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

   <!-- External Style Sheets -->
    <link href="../StyleSheets/ModalPopUp.css" rel="stylesheet" />
    <link href="../StyleSheets/ChatBox.css" rel="stylesheet" />
    <link href="../StyleSheets/Signup.css" rel="stylesheet" />
    <link href="../StyleSheets/ContainersAndForms.css" rel="stylesheet" />

    <!-- Page Style Sheet -->
    <link href="../StyleSheets/SelfRequests.css" rel="stylesheet" />

    <!-- Page JavaScript -->
    <script src="../Scripts/SelfRequests.js"></script>
</asp:Content>



<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<form id="requestsHistoryForm" runat="server">
    <div class="requests-container">
       <h1 class="big-title">Requests History</h1>


        <!-- This placeholder has the content of a normal page when the user has written records -->
        <asp:PlaceHolder ID="regularEntry" runat="server">
            
            <div class="requests">
                <asp:Button UseSubmitBehavior="false" ID="newRequest" runat="server" CssClass="new-request-btn" Text="New Request" OnClick="NewRequest_Click" />

                <!-- Open Requests -->
                <div class="openRequests">

                    <div style="display: flex; align-items: center; justify-content: space-between;">
                        <h2>Open Requests</h2>
                        <div id="confirmClosureDiv" class="confirm-closure-div" runat="server">
                            <asp:Button runat="server" ID="ConfirmClosure" CssClass="close-confirm-btn" Text="Confirm" OnClick="ConfirmClosure_Click" UseSubmitBehavior="false" />
                            <asp:Button runat="server" ID="CancelClosure" CssClass="close-cancel-btn" Text="Cancel" OnClick="CancelClosure_Click" UseSubmitBehavior="false" />
                        </div>
                        <asp:HiddenField ID="hiddenRequestIDField" runat="server" />
                    </div>

                    <asp:Repeater ID="openRequestsRepeater" runat="server">
                        <ItemTemplate>
                            <div class="openRequest">
                                <div class="request-title"><%# Eval("Title") %></div>
                                <div class="vertical-separator"></div>
                                <div class="request-date"><%# Eval("OpenDate", "{0:dd-MM-yyyy HH:mm:ss}") %></div>
                                <div class="vertical-separator"></div>
                                <asp:Button runat="server" CommandArgument='<%#("open@" + Eval("Id") + "_" + Eval("Title")) %>' 
                                    CssClass="open-chat-btn" Text="History" OnCommand="OpenChat_Command" UseSubmitBehavior="false" />
                                <asp:Button runat="server" CommandArgument='<%# Eval("Id") %>' 
                                    CssClass="close-request-btn" Text="Close Request" OnCommand="CloseRequest_Command" UseSubmitBehavior="false" />
                            </div>                           
                        </ItemTemplate>
                    </asp:Repeater>                   
                </div>

                <!-- Closed Requests -->
                <div class="closedRequests">
                    <h2>Closed Requests</h2>
                    <asp:Repeater ID="closedRequestsRepeater" runat="server">
                        <ItemTemplate>
                            <div class="closedRequest">
                                <div class="request-title"><%# Eval("Title") %></div>
                                <div class="vertical-separator"></div>
                                <div class="request-date"><%# Eval("OpenDate", "{0:yyyy-MM-dd HH:mm:ss}") %></div>
                                <div class="vertical-separator"></div>
                                <asp:Button runat="server" CommandArgument='<%#("closed@" + Eval("Id") + "_" + Eval("Title")) %>' 
                                    CssClass="open-chat-btn" Text="History" OnCommand="OpenChat_Command" UseSubmitBehavior="false" />
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>



            <!-- Display Messages -->
            <div style="display: flex; flex-direction: column-reverse;">
                <asp:Label ID="closeSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
                <asp:Label ID="closeFail" runat="server" ForeColor="#caa4ff" Visible="False" />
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
                        <div id="newReplySection" class="newReply" runat="server">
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
                </div>
            </div>
        </asp:PlaceHolder>





        <!-- This placeholder has the content of adding a request when the user has no written records -->
        <asp:PlaceHolder ID="NoDataDiv" runat="server">
            <div class="no-results-div">
                <div>
                    <img src="../images/sourcelibrary/noResultsBanner.png" />
                    <h1>You Have No Available Request Records</h1>
                </div>
                <div style="margin-bottom: 200px;">
                    <h1 style="margin: 20px;">Add a request:</h1>
                    <div style="display: flex; justify-content: center">
                        <asp:Button ID="emptyNewRequest" runat="server" CssClass="empty-new-request-btn" OnClick="NewRequest_Click" />
                    </div>
                </div>

            </div>
        </asp:PlaceHolder> 
    </div>
</form>
</asp:Content>
