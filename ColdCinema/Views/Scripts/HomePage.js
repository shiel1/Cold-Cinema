// Array of movie IDs and company names
//const movieIDs =  movieIDsArr;
//const companyNames = companyNamesArr;

const moviesToDisplay = isLoggedIn ? screeningData : movieData;

const apiKey = 'c3029252bc646b65af788ede317e4803';
const baseUrl = 'https://api.themoviedb.org/3/movie/';


// Function to fetch movie data from TMDb API
async function fetchMovieData(id) {
    const url = `${baseUrl}${id}?api_key=${apiKey}&language=en-US`;
    const response = await fetch(url);
    const data = await response.json();
    return {
        title: data.title,
        description: data.overview,
        duration: data.runtime,
        genres: data.genres.map(genre => genre.name).join(', '),
        backdrop: `https://image.tmdb.org/t/p/original${data.backdrop_path}`
    };
}


let autoSlideTimeout;
let manualDelayTimeout;
let currentIndex = 0;
let isManualSlide = false;


// Function to render the gallery
async function renderGallery() {
    const gallery = document.querySelector('.fullscreen-gallery');
    const indicators = document.querySelector('.indicators');
    const movies = [];

    for (const item of moviesToDisplay) {
        const movie = await fetchMovieData(item.MovieID || item.TMDbID);
        movies.push({
            ...movie,
            id: item.MovieID || item.TMDbID,
            screeningId: item.ScreeningID || null,
            company: item.Company
        });
    }

    // Render the gallery items and indicators
    movies.forEach((movie, index) => {
        const galleryItem = document.createElement('div');
        galleryItem.classList.add('gallery-item');
        const ticketButton = isLoggedIn
            ? `
                <div class="buy-tickets-div">
                    <button class="buy-tickets-btn" onclick="redirectToPurchasePage('${movie.screeningId}')">
                        <i class="fa-solid fa-ticket-simple fa-rotate-90 fa-sm"></i> Buy Tickets
                    </button>
                </div>
            `
            : '';

        galleryItem.innerHTML = `
            <a class="movie-link" href="Movie.aspx?movieId=${movie.id}">
                <div class="movie-backdrop-div">
                    <img class="movie-backdrop" src="${movie.backdrop}" />
                </div>
            </a>
            <div class="movie-identifiers-div">
                <div class="movie-text">
                    <div class="title-identifier"><a class="movie-title-link" href="Movie.aspx?movieId=${movie.id}"><span class="movie-title">${movie.title}</span></a></div>
                    <div class="info-identifiers">
                        <span class="duration">${convertRuntime(movie.duration)}</span>
                        <i class="fa-regular fa-circle fa-xs seperator-dot"></i>
                        <span class="company">${movie.company}</span>
                        <i class="fa-regular fa-circle fa-xs seperator-dot"></i>
                        <span class="genres">${movie.genres}</span>
                    </div>
                    <div class="description-identifier"><span class="description">${convertDescription(movie.description)}</span></div>
                </div>
                ${ticketButton}
            </div>
        `;

        gallery.appendChild(galleryItem);

        // Create indicator
        const indicator = document.createElement('span');
        indicator.classList.add('pagination-bullet');
        if (index === currentIndex) {
            indicator.classList.add('pagination-bullet-active');
        }

        indicator.addEventListener('click', () => {
            // When an indicator is clicked, reset auto slide and go to the specified movie
            clearTimeout(autoSlideTimeout);
            clearTimeout(manualDelayTimeout);

            currentIndex = index;
            isManualSlide = true;
            slideToMovie(index);
            pauseAndRestartAutoSlide();
        });
        indicators.appendChild(indicator);
    });

    // Function to slide to a specific movie
    function slideToMovie(index) {
        const items = document.querySelectorAll('.gallery-item');
        const bullets = document.querySelectorAll('.pagination-bullet');
        // Update the movie items' positions and the active indicator
        items.forEach((item, i) => item.style.transform = `translateX(-${index * 100}%)`);
        bullets.forEach((bullet, i) => bullet.classList.toggle('pagination-bullet-active', i === index));
        currentIndex = index; // Update the current index
    }

    // Auto slide every 8000ms (after the longer delay post-manual click)
    function startAutoSlide() {
        autoSlideTimeout = setTimeout(() => {
            // Only update the index if the manual slide flag is not set
            if (!isManualSlide) {
                currentIndex = (currentIndex + 1) % movies.length;
                slideToMovie(currentIndex);
            }
            startAutoSlide(); // Start the next auto slide after 8000ms
        }, 8000); // 8000ms interval for auto slide
    }

    // Reset and restart the auto slide after a custom delay (10 seconds)
    function pauseAndRestartAutoSlide() {
        // Reset the manual slide flag after the custom delay
        manualDelayTimeout = setTimeout(() => {
            isManualSlide = false;
            startAutoSlide();
        }, 10000); // Custom delay (10 seconds) after clicking an indicator
    }

    startAutoSlide(); // Start the auto slide initially
}

// Initialize the gallery
renderGallery();

function convertRuntime(runtime) {
    let hours = Math.floor(runtime / 60);
    let minutes = runtime % 60;
    return hours + "h " + minutes + "m";;
}

function convertDescription(description) {
    if (description.length > 450) return description.slice(0, 450) + "...";
    return description;
}

function formatDate(dateString) {
    const date = new Date(dateString);
    if (isNaN(date)) return 'Invalid Date'; // handle invalid date

    const day = String(date.getDate()).padStart(2, '0');  // Ensure 2 digits for day
    const month = String(date.getMonth() + 1).padStart(2, '0');  // Ensure 2 digits for month
    const year = String(date.getFullYear()).slice(-2);  // Get last 2 digits of year

    return `${day}/${month}/${year}`;
}

function redirectToPurchasePage(screeningId) {
    // Set the hidden field's value
    document.getElementById('ScreeningIDHF').value = screeningId;

    // Trigger a postback to the server using __doPostBack
    __doPostBack('ScreeningIDHF', screeningId);
}






// Display and inject upcoming movies
document.addEventListener("DOMContentLoaded", function () {
    const apiKey = 'c3029252bc646b65af788ede317e4803';
    const upcomingMoviesDiv = document.querySelector('.upcoming-movies-div');

    // Function to fetch upcoming movies
    async function fetchUpcomingMovies() {
        try {
            const allMovies = [];
            let currentPage = 1;
            let totalPages = 10; // Set a maximum number of pages to retrieve

            // Fetch movies from multiple pages
            while (currentPage <= totalPages) {
                const response = await fetch(`https://api.themoviedb.org/3/movie/upcoming?api_key=${apiKey}&language=en-US&page=${currentPage}`);
                const data = await response.json();

                if (data.total_pages > 10)
                    if (data.total_pages > 20)
                        totalPages = data.total_pages / 2;
                    else totalPages = data.total_pages

                if (data.results && data.results.length > 0) {
                    allMovies.push(...data.results); // Combine results from each page
                }

                // If the current page is the last page (based on TMDb API's total_pages value)
                if (currentPage >= data.total_pages) {
                    break;
                }

                currentPage++;
            }

            // Remove duplicate movies based on the movie id
            const uniqueMovies = Array.from(new Map(allMovies.map(movie => [movie.id, movie])).values());

            // Filter movies that are in the future
            const filteredMovies = uniqueMovies.filter(movie => {
                return new Date(movie.release_date) > new Date();
            });

            // Sort the filtered movies by popularity in descending order
            const topMovies = filteredMovies.sort((a, b) => b.popularity - a.popularity).slice(0, 12); // Get top 12 movies

            // Display the top movies
            displayUpcomingMovies(topMovies);
            checkOverflow();

        } catch (error) {
            console.error("Error fetching upcoming movies:", error);
            upcomingMoviesDiv.innerHTML = "<p>Failed to load upcoming movies.</p>";
        }
    }

    // Function to display upcoming movies
    function displayUpcomingMovies(movies) {
        upcomingMoviesDiv.innerHTML = ''; // Clear previous content

        movies.forEach(movie => {
            // Create movie card structure similar to your top-rated movies display
            const movieCard = document.createElement('div');
            movieCard.classList.add('movie-outer-card');

            movieCard.innerHTML = `
                <div class="movie-card">
                    <a href="Movie.aspx?movieId=${movie.id}">
                        <div class="movie-image-div">
                            <img class="movie-image" src="https://image.tmdb.org/t/p/w500${movie.poster_path}" alt="${movie.title}" />
                        </div>
                        <div class="movie-info">
                            <div class="movie-title"><span class="title-text">${movie.title}</span></div>
                            <div class="movie-year">
                                <span class="year-number">
                                    ${movie.release_date ? formatDate(movie.release_date) : 'Unknown'}
                                </span>
                            </div>
                        </div>
                    </a>
                </div>
            `;

            // Append the movie card to the upcoming movies div
            upcomingMoviesDiv.appendChild(movieCard);
        });
    }

    // Call the function to fetch and display upcoming movies
    fetchUpcomingMovies();
});


// Measure text width of the title to determine if overflowing
function checkOverflow() {
    const titles = document.querySelectorAll('.movie-title');

    titles.forEach(title => {
        if (title.offsetWidth > 390) {
            // If the title's scroll width is greater than its container width, it's overflowing
            title.classList.add('scrolling-title'); // Add the animation class
        } else {
            title.classList.remove('scrolling-title'); // Remove animation if not overflowing
        }
    });
}