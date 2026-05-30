document.addEventListener("DOMContentLoaded", function () {
    let editBTN = document.getElementById("editButton");
    let savelBTN = document.getElementById('saveButton');
    let cancelBTN = document.getElementById("cancelButton");

    function toggleFields() {
        let username = document.getElementById('UsernameTextBox');
        let password = document.getElementById('PasswordTextBox');
        let email = document.getElementById('EmailTextBox');
        let settlementDropdown = document.getElementById("settlementDropDown");
        if (settlementDropdown.style.display === "none") {
            settlementDropdown.style.display = "block";
            username.style.display = "block";
            password.style.display = "block";
            email.style.display = "block";
        } else {
            settlementDropdown.style.display = "none";
            username.style.display = "none";
            password.style.display = "none";
            email.style.display = "none";
        }
    }

    function toggleSaveCancleBTNs() {
        editBTN.style.display = "none"
        cancelBTN.style.display = "block"
        savelBTN.style.display = "block"
    }

    function toggleEditBTN() {
        editBTN.style.display = "block"
        cancelBTN.style.display = "none"
        savelBTN.style.display = "none"
    }



    // Attach the function to the Edit and Cancel buttons
    editBTN.addEventListener("click", function () {
        toggleFields();
        toggleSaveCancleBTNs();
    });

    cancelBTN.addEventListener("click", function () {
        toggleFields();
        toggleEditBTN();
    });
});