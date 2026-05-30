function loadGenres() {
    const genreContainer = document.querySelector('.genre-box');

    // Clear the container first to avoid duplicates
    genreContainer.innerHTML = '';

    // Set a counter to mark each genre
    var counter = 0;
    genresArr.forEach(genre => {
        // Create a label for each checkbox
        const label = document.createElement('label');
        label.classList.add('genre-checkbox');

        // Create the checkbox input
        const checkbox = document.createElement('input');
        checkbox.type = 'checkbox';
        checkbox.id = `genre_${genre.id}`;
        checkbox.name = `genre_${counter++}`;
        checkbox.value = genre.id;

        // Create the span that holds the genre name
        const span = document.createElement('span');
        span.textContent = genre.name;

        // Append checkbox and span to the label
        label.appendChild(checkbox);
        label.appendChild(span);

        // Append the label to the genre container
        genreContainer.appendChild(label);

        // Add checked effect if the genre is marked as candidate for marking
        if (genre.checkedMark) {
            checkbox.checked = true;
            label.classList.add('active');
        }

        // Add event listener to toggle active class when checkbox is clicked
        checkbox.addEventListener('change', function () {
            if (checkbox.checked) {
                label.classList.add('active'); // Add active class when checked
            } else {
                label.classList.remove('active'); // Remove active class when unchecked
            }
        });
    });
}

document.addEventListener("DOMContentLoaded", function () {
    // Deselect All button functionality
    const deselectAllBtn = document.getElementById('deselectAllBtn');

    deselectAllBtn.addEventListener('click', function () {

        const checkboxes = document.querySelectorAll('.genre-checkbox input');
        const labels = document.querySelectorAll('.genre-checkbox');

        checkboxes.forEach(checkbox => {
            checkbox.checked = false; // Unchecked all
        });

        labels.forEach(label => {
            label.classList.remove('active'); // Remove active class from all labels
        });
    });
});

