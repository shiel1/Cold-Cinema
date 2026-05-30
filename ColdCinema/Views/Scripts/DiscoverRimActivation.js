document.addEventListener('DOMContentLoaded', function () {
    // Get all elements with the class "movie-outer-card"
    const movieCards = document.querySelectorAll('.movie-outer-card');

    // Check if there are any elements
    if (movieCards.length > 0) {
        // Loop through the first 5 elements and add the "active-rim" class
        for (let i = 0; i < Math.min(3, movieCards.length); i++) {
            movieCards[i].classList.add('active-rim');
        }
    } else {
        console.log('No elements found with the class "movie-outer-card".');
    }
});