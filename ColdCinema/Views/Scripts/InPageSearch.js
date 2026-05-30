document.addEventListener("DOMContentLoaded", function () {
    const TMDbKey = 'c3029252bc646b65af788ede317e4803';

    // Get elements
    const InPageSearchTextBox = document.getElementById('InPageSearchTextBox');
    const resultsDropdown = document.getElementById('resultsDropdown');
    const manualSrcBtn = document.getElementById('manualSrcBtn');

    // Function to fetch movie search results from TMDb API
    async function searchMoviesInPage(query) {
        const response = await fetch(`https://api.themoviedb.org/3/search/movie?api_key=${TMDbKey}&query=${query}&page=1`);
        const data = await response.json();
        return data.results.sort((a, b) => b.popularity - a.popularity).slice(0, 10);
    }


    // Handle input event for search
    InPageSearchTextBox.addEventListener('input', async (e) => {
        const query = e.target.value.trim();
        if (query.length >= 2) {
            // Clear previous dropdown results
            resultsDropdown.innerHTML = '';
            resultsDropdown.style.display = 'flex';

            // Get search results from TMDb
            const results = await searchMoviesInPage(query);

            // Show only the top 10 most popular results
            const topResults = results;

            // Display results in the dropdown
            topResults.forEach(movie => {
                const isLocal = localMovies.includes(movie.id);
                const posterUrl = movie.poster_path ? `https://image.tmdb.org/t/p/w500/${movie.poster_path}` : "../Images/SourceLibrary/defaultMovie.jpg";
                const itemHTML = `
                <div class="in-page-dropdown-item" data-movie-id="${movie.id}" onclick="window.location.href = 'Movie.aspx?movieId=${movie.id}';">
                  <img src="${posterUrl}" alt="${movie.title}" class="in-page-movie-poster">
                  <span>${movie.title}</span>
                  <span class="indicator">${isLocal ? '<i class="fa-solid fa-circle-check fa-lg" style="color: #63E6BE;"></i>' : '<i class="fa-solid fa-circle-xmark fa-lg" style="color: #fe3939;"></i>'}</span>
                </div>
              `;
                resultsDropdown.innerHTML += itemHTML;
            });
        } else {
            resultsDropdown.style.display = 'none';
        }
    });

    manualSrcBtn.addEventListener('focus', async (e) => {
        const query = InPageSearchTextBox.value.trim();
        if (query.length > 2) {
            // Clear previous dropdown results
            resultsDropdown.innerHTML = '';
            resultsDropdown.style.display = 'flex';

            // Get search results from TMDb
            const results = await searchMoviesInPage(query);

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
                resultsDropdown.innerHTML += itemHTML;
            });
        } else {
            resultsDropdown.style.display = 'none';
        }
    });


    // Handle manual search button click
    manualSrcBtn.addEventListener('click', () => {
        const query = InPageSearchTextBox.value.trim();
        if (query.length > 0) {
            window.location.href = `SearchResults.aspx?query=${encodeURIComponent(query)}`;
        }
    });

    // Close dropdown if clicked outside
    document.addEventListener('click', (e) => {
        if (!resultsDropdown.contains(e.target) && e.target !== InPageSearchTextBox && e.target !== document.getElementById('inputOuterDiv')) {
            resultsDropdown.style.display = 'none';
        }
    });
});