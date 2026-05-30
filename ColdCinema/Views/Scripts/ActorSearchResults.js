// Initialize global variables for actor search
let currentActorPage = 1;
let totalActorPages = 1;
let totalActorResults = 0;

// Function to fetch actors from TMDb API
async function fetchActors(page = 1) {
    try {
        const actorQuery = document.getElementById('ActorSearchTextBox').value;
        const response = await fetch(`${apiBase}/search/person?api_key=${apiKey}&query=${encodeURIComponent(actorQuery)}&page=${page}&language=en-US`);
        const data = await response.json();
        totalActorPages = data.total_pages;
        totalActorResults = data.total_results;

        if (totalActorResults == 0) {
            window.location.href = 'NoExistingContent.aspx';
        }

        const querySpan = document.getElementById('actor-query-text');
        querySpan.innerText = `Showing Search Results For: "${actorQuery}"`;
        renderActors(data.results.sort((a, b) => b.popularity - a.popularity));
        renderActorPagination();
        renderTotalActorResults();
    } catch (error) {
        console.error('Error fetching data:', error);
    }
}

// Function to render the actors on the page
function renderActors(actors) {
    const grid = document.getElementById('actors-grid');
    grid.innerHTML = ''; // Clear previous results

    actors.forEach(actor => {
        const actorCard = document.createElement('div');
        actorCard.classList.add('actor-card');
        const profileUrl = actor.profile_path ? `https://image.tmdb.org/t/p/w500/${actor.profile_path}` : "../Images/SourceLibrary/defaultProfile.jpg";

        // Select the most popular "known for" movie
        const mostPopularKnownFor = actor.known_for.reduce((prev, current) => (prev.popularity > current.popularity) ? prev : current);

        actorCard.innerHTML = `
      <a href="Actor.aspx?actorId=${actor.id}">
        <img src="${profileUrl}" alt="${actor.name}">
        <div class="actor-info">
          <div class="actor-name">${actor.name}</div>
          <div class="actor-known-for">Known for: ${mostPopularKnownFor.title || mostPopularKnownFor.name}</div>
        </div>
      </a>
    `;
        grid.appendChild(actorCard);
    });
}

// Function to render pagination buttons for actors
function renderActorPagination() {
    const pagination = document.getElementById('actor-pagination');
    pagination.innerHTML = ''; // Clear existing pagination buttons

    // Previous button
    const prevButton = document.createElement('button');
    prevButton.textContent = 'Prev';
    prevButton.disabled = currentActorPage === 1;
    prevButton.addEventListener('click', () => changeActorPage(currentActorPage - 1));
    pagination.appendChild(prevButton);

    // Page number display
    const pageDisplay = document.createElement('span');
    pageDisplay.textContent = `Page ${currentActorPage} of ${totalActorPages}`;
    pagination.appendChild(pageDisplay);

    // Next button
    const nextButton = document.createElement('button');
    nextButton.textContent = 'Next';
    nextButton.disabled = currentActorPage === totalActorPages;
    nextButton.addEventListener('click', () => changeActorPage(currentActorPage + 1));
    pagination.appendChild(nextButton);
}

// Function to render total actor results below pagination
function renderTotalActorResults() {
    const resultsCount = document.getElementById('actor-results-count');
    resultsCount.textContent = `Total Results: ${totalActorResults}`;
}

// Function to handle page changes for actors
function changeActorPage(page) {
    if (page < 1 || page > totalActorPages) return;
    currentActorPage = page;
    fetchActors(currentActorPage);
}

// Event listener for actor search button
document.getElementById('actorSrcBtn').addEventListener('click', () => fetchActors(currentActorPage));

document.addEventListener('DOMContentLoaded', () => {
    const querySpan = document.getElementById('actor-query-text');
    querySpan.innerText = "No Results At The Moment...";
});
