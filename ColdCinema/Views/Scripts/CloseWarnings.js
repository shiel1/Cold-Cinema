document.addEventListener("DOMContentLoaded", function () {
    try {
        document.getElementById('closeGuestWarning').addEventListener('click', function () {
            // Hide the warning container when the close button is clicked
            document.getElementById('GuestWarningDiv').style.display = 'none';
        });
    }
    catch { }

    try {
        document.getElementById('closeInvalidIDWarning').addEventListener('click', function () {
            // Hide the warning container when the close button is clicked
            document.getElementById('InvalidIDWarningDiv').style.display = 'none';
        });
    }
    catch { }

    try {
        document.getElementById('closeLackOfDataWarning').addEventListener('click', function () {
            // Hide the warning container when the close button is clicked
            document.getElementById('LackOfDataDiv').style.display = 'none';
        });
    }
    catch { }

});