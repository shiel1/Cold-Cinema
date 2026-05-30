$(document).ready(function () {
    // Create parameters
    var userID = "";
    var username = "";
    var password = "";
    var email = "";
    var settlement = "";
    var roleName = "";


    // Initialize DataTable
    $('#usersTable').DataTable({
        lengthMenu: [5, 10, 20, 30, 50, 100],
        pageLength: 20,  // Default number of entries to show per page
        colReorder: true,
        select: true,
        select: {
            style: 'single'
        },
        // Ensure the control elements is visible by using 'l' for length and 'B' for buttons.
        // More info at: https://datatables.net/reference/option/dom.
        dom: '<"#tableTop"lBf><"#tableBody"rt><"#tableBottom"ip>',
        buttons: [
            {
                text: 'Edit',
                action: function () {

                    if (userID == "") {
                        alert("Please select a row to edit.");
                        return;
                    }

                    if (roleName == "6 - Administrator") {
                        alert("You Cannot edit other admins!");
                        return;
                    }

                    // Populate modal labels
                    $('#UserIDLabel').text(userID);
                    $('#UsernameLabel').text(username);
                    $('#PasswordLabel').text(password);
                    $('#EmailLabel').text(email);
                    $('#CurrentSettlementLabel').text(settlement);
                    $('#RoleNameLabel').text(roleName);




                    // Populate modal inputs
                    document.getElementById('UsernameTextBox').setAttribute('value', username);
                    document.getElementById('PasswordTextBox').setAttribute('value', password);
                    document.getElementById('EmailTextBox').setAttribute('value', email);


                    // Populate modal inputs (drop-downs)
                    document.getElementById('settlementDropDownParam').setAttribute('value', settlement);
                    document.getElementById('settlementDropDownParam').innerText = settlement;
                    document.getElementById('settlementDropDownParam').setAttribute('selected', 'selected');

                    document.getElementById('RoleIdDropdownParam').setAttribute('value', convertNameToID(roleName))
                    document.getElementById('RoleIdDropdownParam').innerText = roleName;
                    document.getElementById('RoleIdDropdownParam').setAttribute('selected', 'selected');


                    // Show the modal
                    $('#editModal').fadeIn();
                }
            },
            {
                text: 'Delete',
                action: function () {
                    if (userID == "") {
                        alert("Please select a row to delete.");
                        return;
                    }

                    if (roleName == "6 - Administrator") {
                        alert("You Cannot delete other admins!");
                        return;
                    }

                    // Populate modal inputs
                    $('#DeleteUserIDLabel').text(userID);
                    $('#DeleteUsernameLabel').text(username);
                    $('#DeleteEmailLabel').text(email);

                    // Show the modal
                    $('#deleteModal').fadeIn();
                }
            },

            { extend: 'copy', text: 'Copy to Clipboard' },
            { extend: 'excel', text: 'Export as Excel' }
        ]
    });


    // Select row and fetch data
    $('#usersTable').on('select.dt', function (e, dt, type, indexes) {
        if (type === 'row') {
            // Get data from the selected row
            let rowData = dt.row(indexes).data();
            console.log('Row selected: ', rowData);

            // Get the ASP.NET HiddenField control's client-side ID
            $("#hiddenUserIDField").val(rowData[0]);

            userID = rowData[0];
            username = rowData[1];
            password = rowData[2];
            email = rowData[3];
            settlement = rowData[4];
            roleName = rowData[5];
        }
    });

    // Deselect row and restore data to default
    $('#usersTable').on('deselect.dt', function (e, dt, type, indexes) {
        if (type === 'row') {
            console.log('Row deselected: ', dt.row(indexes).data());

            $("#hiddenUserIDField").val("");

            userID = "";
            username = "";
            password = "";
            email = "";
            settlement = "";
            roleName = "";
        }
    });

    // Close edit modal when discard is clicked
    $('#discardChanges').click(function () {
        $('#editModal').fadeOut();
    });

    // Close edit modal when 'X' is clicked
    $('#closeEditModal').click(function () {
        $('#editModal').fadeOut();
    });

    // Close delete modal when 'X' is clicked
    $('#closeDeleteModal').click(function () {
        $('#deleteModal').fadeOut();
    });

    // Close modal when cancel is clicked
    $('#cancelDeleting').click(function () {
        $('#deleteModal').fadeOut();
    });
});


function convertNameToID(roleName) {
    if (roleName == "2 - Registered")
        return 2;
    if (roleName == "3 - Company Promoter")
        return 3;
    if (roleName == "4 - Support Team")
        return 4;
    if (roleName == "5 - Theater Manager")
        return 5;
}