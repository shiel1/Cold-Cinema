// Define TMDb API key and base URL
const apiKey = 'c3029252bc646b65af788ede317e4803';
const apiBase = 'https://api.themoviedb.org/3';

// Get the search query from the URL
const urlParams = new URLSearchParams(window.location.search);
const query = urlParams.get('query');
let currentPage = 1;
let totalPages = 1;
let totalResults = 0;

// Function to fetch movies from TMDb API
async function fetchMovies(page = 1) {
    try {
        const response = await fetch(`${apiBase}/search/movie?api_key=${apiKey}&query=${encodeURIComponent(query)}&page=${page}&language=en-US`);
        const data = await response.json();
        totalPages = data.total_pages;
        totalResults = data.total_results;

        if (totalResults == 0) {
            window.location.href = 'NoExistingContent.aspx';
        }

        const querySpan = document.getElementById('query-text');
        querySpan.innerText = `Showing Search Results For: "${query}"`;
        renderMovies(data.results.sort((a, b) => b.popularity - a.popularity));
        renderPagination();
        renderTotalResults();
    } catch (error) {
        console.error('Error fetching data:', error);
    }
}

// Function to render the movies on the page
function renderMovies(movies) {
    const grid = document.getElementById('movies-grid');
    grid.innerHTML = ''; // Clear previous results

    movies.forEach(movie => {
        const movieCard = document.createElement('div');
        movieCard.classList.add('movie-card');
        const isLocal = localMovies.includes(movie.id);
        const posterUrl = movie.poster_path ? `https://image.tmdb.org/t/p/w500/${movie.poster_path}` : "../Images/SourceLibrary/defaultMovie.jpg";
        movieCard.innerHTML = `
      <a href="Movie.aspx?movieId=${movie.id}">
        <img src="${posterUrl}" alt="${movie.title}">
        <div class="movie-info">
          <div class="movie-title">${movie.title}</div>
          <div class="movie-year">${new Date(movie.release_date).getFullYear()}</div>
        </div>
        <span class="result-indicator">${isLocal ? '<i class="fa-solid fa-circle-check fa-lg" style="color: #58fb8d;"></i>' : '<i class="fa-solid fa-circle-xmark fa-lg" style="color: #fe3939;"></i>'}</span>
      </a>
    `;
        grid.appendChild(movieCard);
    });

    checkOverflow()
}

// Function to render pagination buttons
function renderPagination() {
    const pagination = document.getElementById('pagination');
    pagination.innerHTML = ''; // Clear existing pagination buttons

    // Previous button
    const prevButton = document.createElement('button');
    prevButton.textContent = 'Prev';
    prevButton.disabled = currentPage === 1;
    prevButton.addEventListener('click', () => changePage(currentPage - 1));
    pagination.appendChild(prevButton);

    // Page number display
    const pageDisplay = document.createElement('span');
    pageDisplay.textContent = `Page ${currentPage} of ${totalPages}`;
    pagination.appendChild(pageDisplay);

    // Next button
    const nextButton = document.createElement('button');
    nextButton.textContent = 'Next';
    nextButton.disabled = currentPage === totalPages;
    nextButton.addEventListener('click', () => changePage(currentPage + 1));
    pagination.appendChild(nextButton);
}

// Function to render total results below pagination
function renderTotalResults() {
    const resultsCount = document.getElementById('results-count');
    resultsCount.textContent = `Total Results: ${totalResults}`;
}

// Function to handle page changes
function changePage(page) {
    if (page < 1 || page > totalPages) return;
    currentPage = page;
    fetchMovies(currentPage);
}

// Call the function when the page loads
document.addEventListener('DOMContentLoaded', () => {
    if (query) {
        fetchMovies(currentPage);
    } else {
        const querySpan = document.getElementById('query-text');
        querySpan.innerText = "No Results At The Moment...";
    }
});