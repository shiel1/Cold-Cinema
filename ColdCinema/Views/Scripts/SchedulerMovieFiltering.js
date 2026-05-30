function applyCombinedFilters() {
    const searchInput = document.getElementById('movieSearchBox').value.toLowerCase();
    const minRuntime = parseInt(document.getElementById('minRuntime').value);
    const maxRuntime = parseInt(document.getElementById('maxRuntime').value);

    document.getElementById('minRuntimeLabel').textContent = minRuntime;
    document.getElementById('maxRuntimeLabel').textContent = maxRuntime;

    const movies = document.querySelectorAll('.movie-card');

    movies.forEach(movie => {
        const title = movie.getAttribute('data-title').toLowerCase();
        const runtime = parseInt(movie.getAttribute('data-runtime'));

        const matchesSearch = title.includes(searchInput);
        const matchesLength = runtime >= minRuntime && runtime <= maxRuntime;

        movie.style.display = (matchesSearch && matchesLength) ? 'flex' : 'none';
    });
}