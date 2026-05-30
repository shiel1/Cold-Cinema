document.addEventListener("DOMContentLoaded", function () {
    const TMDbKey = 'c3029252bc646b65af788ede317e4803';

    // Get elements for actor search
    const ActorSearchTextBox = document.getElementById('ActorSearchTextBox');
    const actorResultsDropdown = document.getElementById('actorResultsDropdown');
    const actorSrcBtn = document.getElementById('actorSrcBtn');

    // Function to fetch actor search results from TMDb API
    async function searchActorsInPage(query) {
        const response = await fetch(`https://api.themoviedb.org/3/search/person?api_key=${TMDbKey}&query=${query}&page=1`);
        const data = await response.json();
        return data.results.sort((a, b) => b.popularity - a.popularity).slice(0, 10);
    }

    // Handle input event for actor search
    ActorSearchTextBox.addEventListener('input', async (e) => {
        const query = e.target.value.trim();
        if (query.length >= 2) {
            // Clear previous dropdown results
            actorResultsDropdown.innerHTML = '';
            actorResultsDropdown.style.display = 'flex';

            // Get search results from TMDb
            const results = await searchActorsInPage(query);

            // Show only the top 10 most popular results
            const topResults = results;

            // Display results in the dropdown
            topResults.forEach(actor => {
                const profileUrl = actor.profile_path ? `https://image.tmdb.org/t/p/w500/${actor.profile_path}` : "../Images/SourceLibrary/defaultProfile.jpg";
                const itemHTML = `
                <div class="in-page-dropdown-item" data-actor-id="${actor.id}" onclick="window.location.href = 'Actor.aspx?actorId=${actor.id}';">
                  <img src="${profileUrl}" alt="${actor.name}" class="in-page-actor-poster">
                  <span>${actor.name}</span>
                </div>
              `;
                actorResultsDropdown.innerHTML += itemHTML;
            });
        } else {
            actorResultsDropdown.style.display = 'none';
        }
    });

    actorSrcBtn.addEventListener('focus', async (e) => {
        const query = ActorSearchTextBox.value.trim();
        if (query.length > 2) {
            // Clear previous dropdown results
            actorResultsDropdown.innerHTML = '';
            actorResultsDropdown.style.display = 'flex';

            // Get search results from TMDb
            const results = await searchActorsInPage(query);

            // Show only the top 10 most popular results
            const topResults = results;

            // Display results in the dropdown
            topResults.forEach(actor => {
                const profileUrl = actor.profile_path ? `https://image.tmdb.org/t/p/w500/${actor.profile_path}` : "../Images/SourceLibrary/defaultActor.jpg";
                const itemHTML = `
                <div class="in-page-dropdown-item" data-actor-id="${actor.id}" onclick="window.location.href = 'Actor.aspx?actorId=${actor.id}';">
                  <img src="${profileUrl}" alt="${actor.name}" class="in-page-actor-poster">
                  <span>${actor.name}</span>
                </div>
              `;
                actorResultsDropdown.innerHTML += itemHTML;
            });
        } else {
            actorResultsDropdown.style.display = 'none';
        }
    });

    // Close dropdown if clicked outside
    document.addEventListener('click', (e) => {
        if (!actorResultsDropdown.contains(e.target) && e.target !== ActorSearchTextBox) {
            actorResultsDropdown.style.display = 'none';
        }
    });
});