<%@ Page Title="Manage Theaters" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="ManageTheaters.aspx.cs" Inherits="ColdCinema.Views.WebPages.ManageTheaters" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script src="../Scripts/ManageTheaters.js" defer="defer"></script>
    <link href="../StyleSheets/ManageTheaters.css" rel="stylesheet" />
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="BodyContent" runat="server">
<form id="manageTheatersForm" runat="server">
<div class="main-container">
    <h1 class="big-title">Manage Theaters In Cold Cinema</h1>

    <div class="theaters">
        <h2>All Existing Theaters:</h2>
        <div class="theaters-grid">
            <asp:Repeater ID="existingTheatersRepeater" runat="server">
                <ItemTemplate>
                    <div class="theater-card">
                        <div class="upper-card">
                            <img class="theater-img" src='<%# Eval("TheaterPhoto") %>' alt="theater image" />
                            <div class="theater-info">
                                <div class="upper-info">
                                    <span><%# Eval("TheaterName") %></span>
                                    <div class="vertical-separator"></div>
                                    <span><%# Eval("Location") %></span>
                                    <div class="vertical-separator"></div>
                                    <span>Manager ID: <%# Eval("TheaterManagerID") %></span>
                                </div>
                                <div class="horizontal-separator"></div>
                                <div class="lower-info">
                                    <span><%# Eval("TotalCapacity") %> Total Seats (<%# Eval("HallCount") %> halls)</span>
                                </div>
                                
                            </div>
                        </div>
                        <div class="lower-card">
                            <div class="theater-buttons">
                                <asp:Button runat="server" 
                                    CommandArgument='<%# Eval("TheaterID") %>' 
                                    CssClass="manage-btn" 
                                    Text="Manage" 
                                    OnCommand="ManageTheater_Command" />
                                <asp:Button runat="server" 
                                    CommandArgument='<%# Eval("TheaterID") %>' 
                                    CssClass="delete-btn" 
                                    Text="Delete" 
                                    OnClientClick="return showDeleteModal(this);" 
                                    OnCommand="DeleteTheater_Command" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            <div class="theater-card">
                <h1>Add a new theater:</h1>
                <div class="new-theater-btn-div">
                    <asp:Button ID="emptyNewTheater" runat="server" CssClass="empty-new-request-btn" OnClick="NewTheater_Click" Text="" />
                </div>
            </div>
        </div>
    </div>

    <!-- display messages -->
    <div style="display: flex; flex-direction: column-reverse;">
        <asp:Label ID="deleteSuccess" runat="server" ForeColor="#00ffb7" Visible="False" />
        <asp:Label ID="deleteFail" runat="server" ForeColor="#caa4ff" Visible="False" />
    </div>
</div>


<!-- delete confirmation modal -->
<div id="deleteModal" class="modal">
    <div class="modal-content">
        <p>are you sure you want to delete this theater?</p>
        <button type="button" class="theater-confirm-btn" onclick="confirmDelete()">yes</button>
        <button type="button" class="theater-cancel-btn" onclick="cancelDelete()">no</button>
    </div>
</div>
</form>
</asp:Content>
