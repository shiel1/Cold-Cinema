<%@ Page Title="Purchase Tickets" Language="C#" MasterPageFile="~/Views/WebPages/MainMP.Master" AutoEventWireup="true" CodeBehind="PurchaseTickets.aspx.cs" Inherits="ColdCinema.Views.WebPages.PurchaseTickets" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <!-- Generic Page Styling and Script -->
    <link href="../StyleSheets/PurchaseTicketsStyle.css" rel="stylesheet" />
    <script src="../Scripts/PurchaseTicketsScript.js"></script>

    <!-- Styling For Hall Layout Display -->
    <link href="../StyleSheets/SeatDisplay.css" rel="stylesheet" />

    <!-- Styling For Final Receipt -->
    <link href="../StyleSheets/ReceiptStyle.css" rel="stylesheet" />

    <!-- Sources For Payment Form Functionality -->
    <link href="https://fonts.googleapis.com/css?family=Raleway|Rock+Salt|Source+Code+Pro:300,400,600" rel="stylesheet">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/imask/3.4.0/imask.min.js"></script>
    <link href="../StyleSheets/PaymentForm.css" rel="stylesheet" />
    <script src="../Scripts/PaymentForm.js"></script>

    <!-- JavaScrupt Handling QR Downloading Methods -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js"></script>
    <script src="../Scripts/DownloadQr.js"></script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
<form id="form2" runat="server">
<div class="main-payment-container">



    <div class="left-container">
        <div class="GuestPaymentForm" id="PaymentForm" runat="server">
            <div class="payment-title">
                <h1>Payment Information</h1>
            </div>
            <div class="container preload">
                <div class="creditcard">
                    <div class="front">
                        <div id="ccsingle"></div>
                        <svg version="1.1" id="cardfront" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink"
                            x="0px" y="0px" viewBox="0 0 750 471" style="enable-background:new 0 0 750 471;" xml:space="preserve">
                            <g id="Front">
                                <g id="CardBackground">
                                    <g id="Page-1_1_">
                                        <g id="amex_1_">
                                            <path id="Rectangle-1_1_" class="lightcolor grey" d="M40,0h670c22.1,0,40,17.9,40,40v391c0,22.1-17.9,40-40,40H40c-22.1,0-40-17.9-40-40V40
                                    C0,17.9,17.9,0,40,0z" />
                                        </g>
                                    </g>
                                    <path class="darkcolor greydark" d="M750,431V193.2c-217.6-57.5-556.4-13.5-750,24.9V431c0,22.1,17.9,40,40,40h670C732.1,471,750,453.1,750,431z" />
                                </g>
                                <text transform="matrix(1 0 0 1 60.106 295.0121)" id="svgnumber" class="st2 st3 st4">0123 4567 8910 1112</text>
                                <text transform="matrix(1 0 0 1 54.1064 428.1723)" id="svgname" class="st2 st5 st6">VALERY KRIFOX</text>
                                <text transform="matrix(1 0 0 1 54.1074 389.8793)" class="st7 st5 st8">cardholder name</text>
                                <text transform="matrix(1 0 0 1 479.7754 388.8793)" class="st7 st5 st8">expiration</text>
                                <text transform="matrix(1 0 0 1 65.1054 241.5)" class="st7 st5 st8">card number</text>
                                <g>
                                    <text transform="matrix(1 0 0 1 574.4219 433.8095)" id="svgexpire" class="st2 st5 st9">10/25</text>
                                    <text transform="matrix(1 0 0 1 479.3848 417.0097)" class="st2 st10 st11">VALID</text>
                                    <text transform="matrix(1 0 0 1 479.3848 435.6762)" class="st2 st10 st11">THRU</text>
                                    <polygon class="st2" points="554.5,421 540.4,414.2 540.4,427.9 		" />
                                </g>
                                <g id="cchip">
                                    <g>
                                        <path class="st2" d="M168.1,143.6H82.9c-10.2,0-18.5-8.3-18.5-18.5V74.9c0-10.2,8.3-18.5,18.5-18.5h85.3
                                c10.2,0,18.5,8.3,18.5,18.5v50.2C186.6,135.3,178.3,143.6,168.1,143.6z" />
                                    </g>
                                    <g>
                                        <g><rect x="82" y="70" class="st12" width="1.5" height="60" /></g>
                                        <g><rect x="167.4" y="70" class="st12" width="1.5" height="60" /></g>
                                        <g>
                                            <path class="st12" d="M125.5,130.8c-10.2,0-18.5-8.3-18.5-18.5c0-4.6,1.7-8.9,4.7-12.3c-3-3.4-4.7-7.7-4.7-12.3
                                    c0-10.2,8.3-18.5,18.5-18.5s18.5,8.3,18.5,18.5c0,4.6-1.7,8.9-4.7,12.3c3,3.4,4.7,7.7,4.7,12.3
                                    C143.9,122.5,135.7,130.8,125.5,130.8z M125.5,70.8c-9.3,0-16.9,7.6-16.9,16.9c0,4.4,1.7,8.6,4.8,11.8l0.5,0.5l-0.5,0.5
                                    c-3.1,3.2-4.8,7.4-4.8,11.8c0,9.3,7.6,16.9,16.9,16.9s16.9-7.6,16.9-16.9c0-4.4-1.7-8.6-4.8-11.8l-0.5-0.5l0.5-0.5
                                    c3.1-3.2,4.8-7.4,4.8-11.8C142.4,78.4,134.8,70.8,125.5,70.8z" />
                                        </g>
                                        <g><rect x="82.8" y="82.1" class="st12" width="25.8" height="1.5" /></g>
                                        <g><rect x="82.8" y="117.9" class="st12" width="26.1" height="1.5" /></g>
                                        <g><rect x="142.4" y="82.1" class="st12" width="25.8" height="1.5" /></g>
                                        <g><rect x="142" y="117.9" class="st12" width="26.2" height="1.5" /></g>
                                    </g>
                                </g>
                            </g>
                            <g id="Back">
                            </g>
                        </svg>
                    </div>
                    <div class="back">
                        <svg version="1.1" id="cardback" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink"
                            x="0px" y="0px" viewBox="0 0 750 471" style="enable-background:new 0 0 750 471;" xml:space="preserve">
                            <g id="Front"><line class="st0" x1="35.3" y1="10.4" x2="36.7" y2="11" /></g>
                            <g id="Back">
                                <g id="Page-1_2_">
                                    <g id="amex_2_">
                                        <path id="Rectangle-1_2_" class="darkcolor greydark" d="M40,0h670c22.1,0,40,17.9,40,40v391c0,22.1-17.9,40-40,40H40c-22.1,0-40-17.9-40-40V40
                                C0,17.9,17.9,0,40,0z" />
                                    </g>
                                </g>
                                <rect y="61.6" class="st2" width="750" height="78" />
                                <g>
                                    <path class="st3" d="M701.1,249.1H48.9c-3.3,0-6-2.7-6-6v-52.5c0-3.3,2.7-6,6-6h652.1c3.3,0,6,2.7,6,6v52.5
                            C707.1,246.4,704.4,249.1,701.1,249.1z" />
                                    <rect x="42.9" y="198.6" class="st4" width="664.1" height="10.5" />
                                    <rect x="42.9" y="224.5" class="st4" width="664.1" height="10.5" />
                                    <path class="st5" d="M701.1,184.6H618h-8h-10v64.5h10h8h83.1c3.3,0,6-2.7,6-6v-52.5C707.1,187.3,704.4,184.6,701.1,184.6z" />
                                </g>
                                <text transform="matrix(1 0 0 1 621.999 227.2734)" id="svgsecurity" class="st6 st7">985</text>
                                <g class="st8"><text transform="matrix(1 0 0 1 518.083 280.0879)" class="st9 st6 st10">security code</text></g>
                                <rect x="58.1" y="378.6" class="st11" width="375.5" height="13.5" />
                                <rect x="58.1" y="405.6" class="st11" width="421.7" height="13.5" />
                                <text transform="matrix(1 0 0 1 59.5073 228.6099)" id="svgnameback" class="st12 st13">Valery Krifox</text>
                            </g>
                        </svg>
                    </div>
                </div>
            </div>
            <div class="form-container">
                <div class="field-container">
                    <label class="paymentElement" for="HolderName">Name</label>
                    <input class="paymentElement" name="HolderName" id="name" maxlength="20" type="text">
                </div>
                <div class="field-container">
                    <label class="paymentElement" for="CardNumber">Card Number</label><span id="generatecard">test</span>
                    <input class="paymentElement" name="CardNumber" id="cardnumber" type="text" pattern="[0-9 ]*" inputmode="numeric">
                    <svg id="ccicon" class="ccicon" width="750" height="471" viewBox="0 0 750 471" version="1.1" xmlns="http://www.w3.org/2000/svg"
                        xmlns:xlink="http://www.w3.org/1999/xlink">

                    </svg>
                </div>
                <div class="field-container">
                    <label class="paymentElement" for="ExpirationDate">Expiration (mm/yy)</label>
                    <input class="paymentElement" name="ExpirationDate" id="expirationdate" type="text" pattern="[0-9/]*" inputmode="numeric">
                </div>
                <div class="field-container">
                    <label class="paymentElement" for="SecurityCode">Security Code</label>
                    <input class="paymentElement" name="SecurityCode" id="securitycode" type="text" pattern="[0-9]*" inputmode="numeric">
                </div>
            </div>
        </div>


        <div class="LoggedUserPaymentForm" id="LoggedUserPaymentForm" runat="server">
            <div class="PaymentMethods">
                <asp:Repeater ID="rptPaymentMethods" runat="server">
                    <ItemTemplate>
                        <div class="payment-method" onclick="selectPayment(this)" data-methodid='<%# Eval("MethodID") %>'>
                            <input type="radio" name="selectedMethod" value='<%# Eval("MethodID") %>' />
                            <div class="card-info">
                                <strong><%# Eval("CardType") %>:</strong> 
                                **** <%# Eval("CardNumber").ToString().Substring(Eval("CardNumber").ToString().Length - 4) %><br />
                                <strong>Exp:</strong> <%# Eval("ExpiryMonth") %>/<%# Eval("ExpiryYear") %><br />
                                <strong>Cardholder:</strong> <%# Eval("CardHolderName") %>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

            </div>
            <asp:HiddenField ID="hfSelectedMethodID" runat="server" ClientIDMode="Static" />
            <asp:Label ID="StatusLabel" runat="server" ForeColor="#1abc9c" />

            <a href="ManagePaymentMethods.aspx" class="manage-link">Manage your cards <i class="fa-solid fa-arrow-up-right-from-square"></i></a>
        </div>


        <div id="hall-div"><!-- Hall seat view injected here via JavaScript --></div>
    </div>

    <div class="payment-container">
        <div class="receipt-container">
            <div class="receipt">
                <div class="receipt-card cart">
                    <label class="receipt-title paymentElement">RECEIPT</label>
                    <div class="steps">
                        <div class="step">
                            <div>
                                <asp:Label runat="server" ID="ticketCount" ClientIDMode="Static" CssClass="paymentElement" />
                                <asp:Label runat="server" ID="movieTitleAndYear" ClientIDMode="Static" CssClass="paymentElement" />
                                <asp:Label runat="server" ID="theaterName" ClientIDMode="Static" CssClass="paymentElement" />
                                <asp:Label runat="server" ID="hallAndTime" ClientIDMode="Static" CssClass="paymentElement" />
                                <asp:Label runat="server" ID="rowsSeatsBlock" ClientIDMode="Static" CssClass="paymentElement" />
                                <asp:HiddenField runat="server" ID="selectedSeatsAsJson" ClientIDMode="Static" />
                            </div>
                            <hr>
                            <div>
                                <span class="paymentElement">Payment Method</span>
                                <p><asp:Label runat="server" ID="paymentMethod" ClientIDMode="Static" CssClass="paymentElement" /></p>
                                <p><asp:Label runat="server" ID="cardLastDigits" ClientIDMode="Static"  CssClass="paymentElement"/></p>
                            </div>
                            <hr>
                            <div class="payments">
                                <span class="paymentElement">Billing Information</span>
                                <div class="receipt-details">
                                    <span class="paymentElement">Single Ticket Price:</span><asp:Label runat="server" ID="singleTicketMultiply" ClientIDMode="Static" CssClass="paymentElement" />
                                    <span class="paymentElement">Premium Seat Fee:</span><asp:Label runat="server" ID="premiumFeeTicketMultiply" ClientIDMode="Static" CssClass="paymentElement" />
                                    <span class="paymentElement">Subtotal:</span><asp:Label runat="server" ID="totalTicketPrice" ClientIDMode="Static" CssClass="paymentElement" />
                                    <span class="paymentElement">Tax:</span><asp:Label runat="server" ID="calculatedTax" ClientIDMode="Static" CssClass="paymentElement" />
                                    <span class="paymentElement">Website Fee:</span><span class="paymentElement">8.00₪</span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card checkout">
                    <div class="footer">
                        <label class="price paymentElement"><asp:Label runat="server" ID="totalPrice" ClientIDMode="Static" CssClass="paymentElement" /></label>
                        <asp:HiddenField runat="server" ID="totalPriceHiddenField" ClientIDMode="Static" />
                        <asp:Button runat="server" CssClass="checkout-btn" ID="CheckoutBtn" Text="Checkout" OnClientClick="return throwValidation();" OnClick="CheckoutBtn_Click" />
                    </div>
                </div>
            </div>
        </div>

        <asp:Label ID="PaymentConfirmation" runat="server" />

        <div class="QrSection" runat="server" id="QrSectionDiv">

            <div class="QrCodes">
                <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
                        <img class="QrImg" src='<%# Eval("QrCodeBase64") %>' alt="QR Code" />
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <button type="button" id="btnDownloadQr" onclick="downloadQr()">Download Codes</button>
        </div>

    </div>
</div>
</form>
</asp:Content>
