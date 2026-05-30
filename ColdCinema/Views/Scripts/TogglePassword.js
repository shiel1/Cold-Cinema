document.addEventListener("DOMContentLoaded", function () {
    // Get all divs with the class 'togglePasswordDiv'
    var divCollection = document.getElementsByClassName('togglePasswordDiv');

    // Loop over each div and add the necessary functionality
    for (let i = 0; i < divCollection.length; i++) {
        var iconDiv = divCollection[i];
        var passwordInput = iconDiv.previousElementSibling.firstElementChild ; // The password input

        // Create the eye icons for toggling password visibility
        iconDiv.innerHTML = `
            <div class="slashedEyeDiv"><i class="fa-regular fa-eye-slash fa-xl"></i></div>
            <div class="openEyeDiv"><i class="fa-regular fa-eye fa-xl"></i></div>
        `;

        // Reference to both eye icons
        var slashedEyeDiv = iconDiv.querySelector('.slashedEyeDiv');
        var openEyeDiv = iconDiv.querySelector('.openEyeDiv');

        // Initially, the password input is hidden (type="password")
        passwordInput.type = "password";

        // Hide the open eye icon and show the slashed eye icon initially
        openEyeDiv.style.display = 'none';

        // Event listener for toggling visibility
        slashedEyeDiv.addEventListener('click', function () {
            passwordInput.type = 'text'; // Show password
            slashedEyeDiv.style.display = 'none';
            openEyeDiv.style.display = 'block';
        });

        openEyeDiv.addEventListener('click', function () {
            passwordInput.type = 'password'; // Hide password
            openEyeDiv.style.display = 'none';
            slashedEyeDiv.style.display = 'block';
        });
    }
});