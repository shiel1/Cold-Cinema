const container = document.getElementById('starscontainer');
const ratingStars = document.querySelector('.rating-stars');
const ratingNumber = document.querySelector('.rating-number');
const selectedRatingField = document.querySelector('#selectedRating'); // Hidden field
const totalStars = 10;
let savedRating = localStorage.getItem('rating') ? parseFloat(localStorage.getItem('rating')) : 0;

// First time load
handleMouseOut()


// Function to render the stars based on the saved rating
function renderStars() {
    ratingStars.innerHTML = ''; // Clear existing stars
    const selectedRating = parseFloat(selectedRatingField.value); // Get value from hidden field

    for (let i = 1; i <= totalStars; i++) {
        const star = document.createElement('i');
        if (i <= selectedRating) {
            star.classList.add('fa-solid', 'fa-star');
        } else {
            star.classList.add('fa-regular', 'fa-star');
        }
        ratingStars.appendChild(star);
    }
}

// Function to update the rating number (hovered value)
function updateRatingNumber(value) {
    ratingNumber.textContent = value;
}

// Function to handle hovering
function handleHover(event) {
    const starIndex = Array.from(ratingStars.children).indexOf(event.target);
    const hoverRating = starIndex + 1;
    updateRatingNumber(hoverRating);

    // Apply hover effect (filled stars)
    Array.from(ratingStars.children).forEach((star, index) => {
        if (index < hoverRating) {
            star.classList.remove('fa-regular');
            star.classList.add('fa-solid', 'fa-star');
        } else {
            star.classList.remove('fa-solid', 'fa-star');
            star.classList.add('fa-regular', 'fa-star');
        }
    });
}

// Function to handle mouseout (when user stops hovering)
function handleMouseOut() {
    // Retrieve the value from the hidden field #selectedRating
    const selectedRating = parseFloat(selectedRatingField.value);

    // Update the rating number span to reflect the value in the hidden field
    updateRatingNumber(selectedRating);

    // Re-render the stars based on the selected rating (stored in the hidden field)
    renderStars();
}

// Function to handle click event to save rating
function handleClick(event) {
    const starIndex = Array.from(ratingStars.children).indexOf(event.target);
    const selectedRating = starIndex + 1;
    selectedRatingField.value = selectedRating; // Update hidden field
    localStorage.setItem('rating', selectedRating); // Save rating to localStorage
    renderStars(); // Re-render stars based on selected rating
}

// Initialize the stars and handle hover/click
renderStars();

ratingStars.addEventListener('mouseover', handleHover);
container.addEventListener('mouseleave', handleMouseOut); // Detect when user stops hovering
ratingStars.addEventListener('click', handleClick);