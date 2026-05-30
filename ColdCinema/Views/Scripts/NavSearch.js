document.addEventListener("DOMContentLoaded", function () {
    const TMDbAPIKey = 'c3029252bc646b65af788ede317e4803'; // Replace with your actual TMDb API Key

    // Get elements
    const searchTextBox = document.getElementById('TMDbSearchTextBox');
    const searchDropdown = document.getElementById('searchDropdown');
    const manualSearchButton = document.getElementById('manualSearchButton');

    // Function to fetch movie search results from TMDb API
    async function searchMovies(query) {
        const response = await fetch(`https://api.themoviedb.org/3/search/movie?api_key=${TMDbAPIKey}&query=${query}&page=1`);
        const data = await response.json();
        return data.results.sort((a, b) => b.popularity - a.popularity).slice(0, 10);
    }


    // Handle input event for search
    searchTextBox.addEventListener('input', async (e) => {
        const query = e.target.value.trim();
        if (query.length >= 2) {
            // Clear previous dropdown results
            searchDropdown.innerHTML = '';
            searchDropdown.style.display = 'flex';

            // Get search results from TMDb
            const results = await searchMovies(query);

            // Show only the top 10 most popular results
            const topResults = results;

            // Display results in the dropdown
            topResults.forEach(movie => {
                const isLocal = localMovies.includes(movie.id);
                const posterUrl = movie.poster_path ? `https://image.tmdb.org/t/p/w500/${movie.poster_path}` : "../Images/SourceLibrary/defaultMovie.jpg";
                const itemHTML = `
                <div class="dropdown-item" data-movie-id="${movie.id}" onclick="window.location.href = 'Movie.aspx?movieId=${movie.id}';">
                  <img src="${posterUrl}" alt="${movie.title}" class="movie-poster">
                  <span>${movie.title.length > 60 ? movie.title.trim(0, 57) + "..." : movie.title}</span>
                  <span class="indicator">${isLocal ? '<i class="fa-solid fa-circle-check fa-lg" style="color: #63E6BE;"></i>' : '<i class="fa-solid fa-circle-xmark fa-lg" style="color: #fe3939;"></i>'}</span>
                </div>
              `;
                searchDropdown.innerHTML += itemHTML;
            });
        } else {
            searchDropdown.style.display = 'none';
        }
    });

    manualSearchButton.addEventListener('focus', async (e) => {
        const query = searchTextBox.value.trim();
        if (query.length > 2) {
            // Clear previous dropdown results
            searchDropdown.innerHTML = '';
            searchDropdown.style.display = 'flex';

            // Get search results from TMDb
            const results = await searchMovies(query);

            // Show only the top 10 most popular results
            const topResults = results;

            // Display results in the dropdown
            topResults.forEach(movie => {
                const isLocal = localMovies.includes(movie.id);
                const posterUrl = movie.poster_path ? `https://image.tmdb.org/t/p/w500/${movie.poster_path}` : "../Images/SourceLibrary/defaultMovie.jpg";
                const itemHTML = `
                <div class="dropdown-item" data-movie-id="${movie.id}" onclick="window.location.href = 'Movie.aspx?movieId=${movie.id}';">
                  <img src="${posterUrl}" alt="${movie.title}" class="movie-poster">
                  <span>${movie.title.length > 60 ? movie.title.trim(0, 57) + "..." : movie.title}</span>
                  <span class="indicator">${isLocal ? '<i class="fa-solid fa-circle-check fa-lg" style="color: #63E6BE;"></i>' : '<i class="fa-solid fa-circle-xmark fa-lg" style="color: #fe3939;"></i>'}</span>
                </div>
              `;
                searchDropdown.innerHTML += itemHTML;
            });
        } else {
            searchDropdown.style.display = 'none';
        }
    });


    // Handle manual search button click
    manualSearchButton.addEventListener('click', () => {
        const query = searchTextBox.value.trim();
        if (query.length > 0) {
            window.location.href = `SearchResults.aspx?query=${encodeURIComponent(query)}`;
        }
    });

    // Close dropdown if clicked outside
    document.addEventListener('click', (e) => {
        if (!searchDropdown.contains(e.target) && e.target !== searchTextBox && e.target !== document.getElementById('inputOuterDiv')) {
            searchDropdown.style.display = 'none';
        }
    });
});