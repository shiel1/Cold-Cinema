$(document).ready(function () {
    // Create parameters
    var requestID = "";
    var userID = "";
    var title = "";
    var username = "";
    var status = "";



    // Initialize DataTable
    $('#requestsTable').DataTable({
        lengthMenu: [5, 10, 20, 30, 50, 100],
        pageLength: 10,  // Default number of entries to show per page
        select: true,
        select: {
            style: 'single'
        },
        dom: '<"#tableTop"lBf><"#tableBody"rt><"#tableBottom"ip>',  // Ensure the control elements is visible by using 'l' for length and 'B' for buttons. More info at: https://datatables.net/reference/option/dom.
        buttons: [
            {
                text: 'ReOpen',
                action: function () {
                    if (requestID == "") {
                        alert("Please select a row to activate.");
                        return;
                    }

                    if (status == "Open") {
                        alert("This request is already active.");
                        return;
                    }


                    // clicking a button to call function to activate the request
                    $("#openRequest").trigger("click");
                }
            },
            {
                text: 'Delete',
                action: function () {
                    if (requestID == "") {
                        alert("Please select a row to delete.");
                        return;
                    }


                    // Populate modal inputs
                    $('#DeleteRequestIDLabel').text(requestID);
                    $('#DeleteUserIDLabel').text(userID);
                    $('#DeleteRequestUsernameLabel').text(username);
                    $('#DeleteRequestTitleLabel').text(title);
                    


                    // Show the modal
                    $('#deleteModal').fadeIn();
                }
            },            

            { extend: 'copy', text: 'Copy to Clipboard' },
            { extend: 'excel', text: 'Export as Excel' }
        ]
    });


    // Select row and fetch data
    $('#requestsTable').on('select.dt', function (e, dt, type, indexes) {
        if (type === 'row') {
            // Get data from the selected row
            let rowData = dt.row(indexes).data();
            console.log('Row selected: ', rowData);

            // Get the ASP.NET HiddenField control's client-side ID
            $("#hiddenRequestIDField").val(rowData[0]);
            $("#hiddenUserIDField").val(rowData[1]);
            $("#hiddenUsernameField").val(rowData[3]);
            $("#hiddenRequestTitleField").val(rowData[2]);
            $("#hiddenRequestStatusField").val(rowData[5]);
            

            requestID = rowData[0];
            userID = rowData[1];
            title = rowData[2];
            username = rowData[3],
            status = rowData[5];
        }
    });

    // Deselect row and restore data to default
    $('#requestsTable').on('deselect.dt', function (e, dt, type, indexes) {
        if (type === 'row') {
            console.log('Row deselected: ', dt.row(indexes).data());

            $("#hiddenRequestIDField").val("");
            $("#hiddenUserIDField").val("");
            $("#hiddenUsernameField").val("");
            $("#hiddenRequestTitleField").val("");
            $("#hiddenRequestStatusField").val("");

            requestID = "";
            userID = "";
            title = "";
            username = "";
            status = "";
        }
    });

    // Close inspect modal when 'X' is clicked
    $('#closeReplyModal').click(function () {
        $("#hiddenRequestIDField").val("");
        $('#replyModal').fadeOut();
    });

    // Close delete modal when 'X' is clicked
    $('#closeDeleteModal').click(function () {
        $("#hiddenRequestIDField").val("");
        $('#deleteModal').fadeOut();
    });

    // Close delete modal when cancel is clicked
    $('#cancelDeleting').click(function () {
        $('#deleteModal').fadeOut();
    });


    $('#inspectBtn').click(function () {

        if (requestID == "") {
            alert("Please select a row to inspect.");
            return false;
        }

        if (status == "Closed") {
            alert("This request is closed! Activate it to inspect.");
            return false;
        }
    });
});



























//function AjaxCallLoadReplies(requestId) {
//    $.ajax({
//        type: "POST",
//        url: "ManageRequests.aspx/LoadReplies", // Replace with the correct page
//        data: JSON.stringify({ requestId: requestId }),
//        contentType: "application/json; charset=utf-8",
//        dataType: "json",
//        success: function (response) {
//            console.log(response.d); // response.d contains the List<Message>
//        },
//        error: function (xhr, status, error) {
//            console.error("Error loading replies: " + error);
//        }
//    });
//}