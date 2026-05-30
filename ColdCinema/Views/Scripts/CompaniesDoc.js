// JavaScript for toggling the movie list visibility
function toggleMovies(icon) {
    var movieList = icon.closest('.company-item').querySelector('.company-movies-list');

    // Remove border of the first item in the list
    var firstItem = movieList.firstElementChild; // Ensure it's an element, not a text node
    if (firstItem) {
        firstItem.style.border = 'none';
        firstItem.style.padding = '0px';
    }

    // Check if the movie list is currently hidden
    if (movieList.style.display === 'none' || movieList.style.display === '') {

        // Show the movie list
        movieList.style.display = 'flex';

        setTimeout(function () {
            movieList.style.maxHeight = '768px';
            movieList.style.padding = '20px 20px';
        }, 5); // Match the animation duration

        icon.innerHTML = '<i class="fa-solid fa-minus fa-lg"></i>';
    } else {
        // Hide the movie list
        movieList.style.maxHeight = '0px';

        movieList.style.padding = '0px 20px';

        // Change the icon back to plus
        icon.innerHTML = '<i class="fa-solid fa-plus fa-lg"></i>';

        // Delay hiding the content to allow animation to complete
        setTimeout(function () {
            movieList.style.display = 'none';
        }, 500); // Match the animation duration
    }
}
