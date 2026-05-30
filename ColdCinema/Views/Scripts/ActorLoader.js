const urlParams = new URLSearchParams(window.location.search);
const actorId = urlParams.get('actorId');
const apiKey = 'c3029252bc646b65af788ede317e4803';
const apiUrl = 'https://api.themoviedb.org/3/person/';
let allMovies = []; // Store movies globally

// Fetch actor data
async function fetchActorData(actorId) {
    const actorInfoUrl = `${apiUrl}${actorId}?api_key=${apiKey}&language=en-US`;
    const actorImageUrl = `${apiUrl}${actorId}/images?api_key=${apiKey}`;
    const actorMovieUrl = `${apiUrl}${actorId}/movie_credits?api_key=${apiKey}&language=en-US`;

    const actorResponse = await fetch(actorInfoUrl);
    const imageResponse = await fetch(actorImageUrl);
    const movieResponse = await fetch(actorMovieUrl);

    if (!actorResponse.ok || !imageResponse.ok || !movieResponse.ok) {
        throw new Error('Failed to fetch actor data');
    }

    const actorData = await actorResponse.json();
    const imageData = await imageResponse.json();
    const movieData = await movieResponse.json();

    // Actor Details
    document.getElementById('actor-name').textContent = actorData.name;
    document.getElementById('actor-bio').textContent = actorData.biography || 'No biography available.';
    document.getElementById('actor-known-for').textContent = actorData.known_for_department || 'Not available';
    document.getElementById('actor-years').textContent = '(' + actorData.birthday != null ? formatDate(actorData.birthday) : 'Birth date not available' + actorData.deathday != 'null' ? ' - ' + formatDate(actorData.deathday) : '' + ')';

    createListOfNames(actorData.also_known_as);


    // Actor Photo
    const actorPhoto = actorData.profile_path
        ? `https://image.tmdb.org/t/p/w500${actorData.profile_path}`
        : 'https://via.placeholder.com/250x375.png?text=No+Image';
    document.getElementById('actor-photo').src = actorPhoto;



    // Actor Images (extra photos)
    const images = imageData.profiles || [];
    let imageGalleryHTML = '';
    images.forEach(image => {
        imageGalleryHTML += `<img src="https://image.tmdb.org/t/p/w500${image.file_path}" alt="Actor Image" />`;
    });

    // Insert the images into the gallery
    document.getElementsByClassName('left-section').item(0).insertAdjacentHTML('beforeend', `<div class="gallery">${imageGalleryHTML}</div>`);

    // Once images are inserted, add click event listeners to all images in the gallery
    const galleryImages = document.querySelectorAll('.gallery img');
    const actorPhotoElement = document.getElementById('actor-photo');

    galleryImages.forEach(image => {
        image.addEventListener('click', function () {
            // When an image is clicked, replace the main actor photo with the clicked image's source
            actorPhotoElement.src = image.src;
        });
    });


    allMovies = movieData.cast; // Save all movies globally
    renderMovies(); // Initial render
}

function renderMovies() {
    const query = document.getElementById('movie-search').value.toLowerCase();
    const sortBy = document.querySelector('input[name="sort"]:checked').value;

    let filteredMovies = allMovies.filter(movie =>
        (movie.title || movie.name).toLowerCase().includes(query)
    );

    switch (sortBy) {
        case 'title':
            filteredMovies.sort((a, b) =>
                (a.title || a.name).localeCompare(b.title || b.name)
            );
            break;
        case 'popularity':
            filteredMovies.sort((a, b) => b.popularity - a.popularity);
            break;
        case 'release_date':
            filteredMovies.sort((a, b) =>
                new Date(b.release_date || '1900-01-01') - new Date(a.release_date || '1900-01-01')
            );
            break;
    }

    const movieList = document.getElementById('actor-movie-list');
    movieList.innerHTML = '';

    filteredMovies.forEach(movie => {
        const posterUrl = movie.poster_path
            ? `https://image.tmdb.org/t/p/w500${movie.poster_path}`
            : '../Images/SourceLibrary/defaultMovie.jpg';
        const year = movie.release_date ? movie.release_date.split('-')[0] : 'N/A';

        const movieCard = `
            <div class="movie-card">
                <a href="Movie.aspx?movieId=${movie.id}">
                    <img src="${posterUrl}" alt="${movie.title || movie.name}" />
                    <div class="movie-card-info">
                        <h3>${movie.title || movie.name}</h3>
                        <p>${year}</p>
                    </div>
                </a>
            </div>
        `;
        movieList.insertAdjacentHTML('beforeend', movieCard);
    });
}

// Attach event listeners
document.getElementById('movie-search').addEventListener('input', renderMovies);
document.getElementById('sort-options').addEventListener('change', renderMovies);



if (actorId) {
    fetchActorData(actorId);
} else {

}

function createListOfNames(names) {
    const container = document.getElementById('actor-also-known-as');

    if (names && Array.isArray(names)) {
        container.innerHTML = '';
        names.forEach(alias => {
            // Create a new span element
            const span = document.createElement('span');
            span.textContent = alias;
            span.classList.add('actor-name');
            container.appendChild(span);
        });
    } else {
        // If no aliases are available, display a default message
        container.textContent = 'Not available';
    }
}


function formatDate(inputDate) {
    // List of months as words
    const months = [
        'January', 'February', 'March', 'April', 'May', 'June',
        'July', 'August', 'September', 'October', 'November', 'December'
    ];

    // Split the input date into year, month, and day
    const [year, month, day] = inputDate.split('-');

    // Convert month to the word format (adjust index because array is 0-based)
    const monthName = months[parseInt(month, 10) - 1];

    // Format and return the result
    return `${monthName} ${parseInt(day, 10)}, ${parseInt(year, 10)}`;
}