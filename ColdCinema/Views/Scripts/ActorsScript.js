function loadActors(actors) {
    document.addEventListener("DOMContentLoaded", function () {
        // Actor Search
        async function searchActors(query) {
            const apiKey = 'c3029252bc646b65af788ede317e4803';
            const url = `https://api.themoviedb.org/3/search/person?api_key=${apiKey}&query=${query}`;
            const response = await fetch(url);
            const data = await response.json();
            // Sort by popularity and limit to 10 results
            return data.results.sort((a, b) => b.popularity - a.popularity).slice(0, 10);
        }

        // Update Actor Search Results
        document.getElementById('actor-search').addEventListener('input', async function (e) {
            const query = e.target.value.trim();
            const resultsList = document.getElementById('actor-search-results');

            // Start searching only when query is longer than 2 letters
            if (query.length >= 2) {
                const actors = await searchActors(query);
                updateActorSearchResults(actors);
            } else {
                // Hide results if input is empty
                resultsList.innerHTML = '';
                resultsList.style.display = 'none'; // Hide the result list
            }
        });

        function updateActorSearchResults(actors) {
            const resultsList = document.getElementById('actor-search-results');
            resultsList.innerHTML = ''; // Clear previous

            if (actors.length > 0) {
                resultsList.style.display = 'block'; // Show the result list

                actors.forEach(actor => {
                    const listItem = document.createElement('li');
                    listItem.classList.add('actor-result-item');

                    // Create an image element for actor's photo
                    const img = document.createElement('img');
                    img.src = actor.profile_path
                        ? `https://image.tmdb.org/t/p/w500${actor.profile_path}`
                        : '../Images/SourceLibrary/defaultProfile.jpg'; // Fallback image
                    img.alt = actor.name;
                    img.classList.add('actor-photo');

                    const nameSpan = document.createElement('span');
                    nameSpan.textContent = actor.name;

                    listItem.appendChild(img); // Add image
                    listItem.appendChild(nameSpan); // Add actor name

                    // Click to add actor to the list
                    listItem.addEventListener('click', function () {
                        addActorToList(actor);
                    });
                    resultsList.appendChild(listItem);
                });
            }
        }

        // Add Actor to List
        function addActorToList(actor) {
            const selectedActorsDiv = document.getElementById('selected-actors');
            const existingActor = selectedActorsDiv.querySelector(`[data-actor-id="${actor.id}"]`);

            if (existingActor) return; // Don't add the same actor twice

            // Limit the list of selected actor to 20 selections
            if (selectedActorsDiv.children.length >= 20) {
                alert("You can only select up to 20 actors.");
                return;
            }

            const actorItem = document.createElement('div');
            actorItem.dataset.actorId = actor.id;
            actorItem.classList.add('selected-actor');

            // Create an image element for actor's photo
            const img = document.createElement('img');
            img.src = actor.profile_path
                ? `https://image.tmdb.org/t/p/w500${actor.profile_path}`
                : '../Images/SourceLibrary/defaultProfile.jpg';
            img.alt = actor.name;
            img.classList.add('actor-photo');

            const nameSpan = document.createElement('span');
            nameSpan.textContent = actor.name;

            const nameField = document.createElement('input');
            nameField.type = 'hidden';
            nameField.classList.add('selected-actor-field');
            nameField.value = actor.name + '_' + actor.id + '_' + actor.profile_path;

            const removeButton = document.createElement('button');
            removeButton.textContent = 'Remove';
            removeButton.classList.add('remove-btn');
            removeButton.addEventListener('click', function () {
                actorItem.remove();
            });

            actorItem.appendChild(img); // Add image
            actorItem.appendChild(nameSpan); // Add actor name
            actorItem.appendChild(nameField) // Add actor hidden field
            actorItem.appendChild(removeButton); // Add remove button

            selectedActorsDiv.appendChild(actorItem);
        }

        // Clear All Actors
        document.getElementById('deselect-actors').addEventListener('click', function () {
            document.getElementById('selected-actors').innerHTML = '';
        });

        // Set name property for each selected actor's div
        document.getElementById('saveActors').addEventListener('click', function () {
            console.log("Naming the selected actors...")
            const selectedCollection = document.getElementsByClassName("selected-actor-field");
            for (let i = 0; i < selectedCollection.length; i++) {
                if (selectedCollection[i] != null) {
                    selectedCollection[i].name = `actor_${i}`;
                }
            }
        });



        // Add actors to the list from the saved actors in the database
        actors.forEach(actor => {
            addActorToList(actor);
        });
    });
}    