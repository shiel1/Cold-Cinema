document.addEventListener("DOMContentLoaded", function () {
    // Movie script

    const apiKey = 'c3029252bc646b65af788ede317e4803';

    async function searchMovies(query) {
        const url = `https://api.themoviedb.org/3/search/movie?api_key=${apiKey}&query=${query}`;
        const response = await fetch(url);
        const data = await response.json();
        // Sort by popularity and limit to 10 results
        return data.results.sort((a, b) => b.popularity - a.popularity).slice(0, 10);
    }

    async function searchActorsInMovie(movieID) {
        const url = `https://api.themoviedb.org/3/movie/${movieID}/credits?api_key=${apiKey}`;
        const response = await fetch(url);
        const data = await response.json();
        return data.cast;
    }

    async function getMovieLength(movieID) {
        const url = `https://api.themoviedb.org/3/movie/${movieID}?api_key=${apiKey}`;
        const response = await fetch(url);
        const data = await response.json();
        return data.runtime;
    }

    document.getElementById('movie-search').addEventListener('input', async function (e) {
        const query = e.target.value.trim();
        const resultsList = document.getElementById('movie-search-list');

        // Start searching only when query is longer than 2 letters
        if (query.length >= 2) {
            const movies = await searchMovies(query);
            await updateMovieSearchResults(movies);
        } else {
            // Hide results if input is empty
            resultsList.innerHTML = '';
            resultsList.style.display = 'none'; // Hide the result list
        }
    });

    async function updateMovieSearchResults(movies) {
        const resultsList = document.getElementById('movie-search-list');
        resultsList.innerHTML = ''; // Clear previous

        if (movies.length > 0) {
            resultsList.style.display = 'block'; // Show the result list

            //const counter = 0;
            movies.forEach(movie => {
                const listItem = document.createElement('li');
                listItem.classList.add('movie-result-item');

                // Create an image element for actor's photo
                const img = document.createElement('img');
                img.src = movie.poster_path
                    ? `https://image.tmdb.org/t/p/w500/${movie.poster_path}`
                    : '../Images/defaultMovie.jpg'; // Fall-back image
                img.alt = movie.title;
                img.classList.add('movie-photo');

                const nameSpan = document.createElement('span');
                nameSpan.textContent = movie.title;

                listItem.appendChild(img); // Add image
                listItem.appendChild(nameSpan); // Add title

                // Click to add movie to the selected movie div
                listItem.addEventListener('click', async function () {
                    const castList = await searchActorsInMovie(movie.id);
                    const movieRuntime = await getMovieLength(movie.id);
                    addMovieToDisplay(movie, castList, movieRuntime);
                });
                resultsList.appendChild(listItem);
            });
        }
    }

    function addMovieToDisplay(movie, castList, movieRuntime) {

        const selectedMovieDiv = document.getElementById('selectedMovieInfo');

        // Limit the user to only select 1 movie
        if (selectedMovieDiv.children.length >= 1) {
            alert("Error! Cannot insert more than 1 movie at a time.");
            return;
        }         


        const today = new Date();
        const movieReleaseDate = new Date(movie.release_date);


        // Check if the release date is valid
        if (isNaN(movieReleaseDate)) {
            alert("This movie has limited data!");
            return;
        }

        // Compare the two dates
        if (movieReleaseDate > today) {
            alert("This movie is still in production! Please select released movies only.");
            return;
        }


        const movieItem = document.createElement('div');
        movieItem.dataset.movieId = movie.id;
        movieItem.classList.add('selected-movie');

        // Create an image element for actor's photo
        const img_src = movie.poster_path
            ? `https://image.tmdb.org/t/p/w500/${movie.poster_path}`
            : '../Images/defaultMovie.jpg';


        const movieInfoItem = document.createElement('div');
        movieInfoItem.classList.add('selected-movie-card');
        movieInfoItem.innerHTML = `
            <div class="movie-poster"><img src="${img_src}" alt="Movie Poster" class="movie-poster" /></div>            
            <h3>${movie.title}</h3>
            <div class="movie-info">
                <span><strong>TMDb ID:</strong> ${movie.id}</span>
                <span><strong>Release Date:</strong> ${movie.release_date}</span>
                <span><strong>Movie Length:</strong> ${convertMinutesToTime(movieRuntime)}</span>
                <span><strong>Description:</strong> ${convertDescription(movie.overview)}</span>
            </div>
            <div class="genre-list"><p><strong>Genres:</strong> ${convertGenreIDsArrayToNameArray(movie.genre_ids).join(', ')}.</p></div>
            <div class="actor-list"><p><strong>Actors:</strong> ${convertActorsArrayToNameArray(castList).slice(0, 8).join(', ')} and more.</p></div>                       
            `;

        const removeButton = document.createElement('button');
        removeButton.textContent = 'Remove';
        removeButton.classList.add('remove-btn');
        removeButton.addEventListener('click', function () {
            movieItem.remove();
            movieInfoItem.remove();
            document.getElementById('selectedPosterPath').value = "";
            document.getElementById('selectedTitle').value = "";
            document.getElementById('selectedTMDBId').value = "";
            document.getElementById('selectedReleaseDate').value = "";
            document.getElementById('selectedRuntime').value = "";
            document.getElementById('selectedDescription').value = "";
            document.getElementById('selectedGenres').value = "";
            document.getElementById('selectedActors').value = "";
        });


        movieItem.appendChild(removeButton); // Add remove button

        selectedMovieDiv.appendChild(movieInfoItem);
        selectedMovieDiv.appendChild(movieItem);

        // Add the selected movie values to hidden fields
        setSelectedMovieData(img_src, movie.title, movie.id, movie.release_date, movieRuntime, movie.overview, convertGenreIDsArrayToGenreInfoArray(movie.genre_ids), convertActorArrayToActorInfoArray(castList));
    }

    function convertDescription(description) {
        if (description.length > 180) return description.slice(0, 180) + "...";
        return description;
    }

    function convertMinutesToTime(runtime) {
        let hours = Math.floor(runtime / 60);
        let minutes = runtime % 60;
        return hours + " hours, " + minutes + " minutes";;
    }

    function convertGenreIDsArrayToGenreInfoArray(genreIDsArr) {
        let genreInfoArr = [];
        let counter = 0;
        genreIDsArr.forEach(genreID => {
            genresArr.forEach(genreInfo => {
                if (genreInfo.id == genreID)
                    genreInfoArr[counter] = "{id:" + genreInfo.id + ",name:" + genreInfo.name + "}";
            });
            counter++;
        });
        return genreInfoArr; //use the existing genres arr
    }

    function convertActorArrayToActorInfoArray(actorInfoArr) {
        let newActorInfoArr = [];
        let counter = 0;
        actorInfoArr.forEach(actor => {
            if (counter >= 15)
                return newActorInfoArr;
            newActorInfoArr[counter++] = "{id:" + actor.id + ",name:" + actor.name + ",profile_path:" + actor.profile_path + "}";
        });
        return newActorInfoArr;
    }

    function convertGenreIDsArrayToNameArray(genreIDsArr) {
        let nameArr = [];
        let counter = 0;
        genreIDsArr.forEach(genreID => {
            genresArr.forEach(genreInfo => {
                if (genreInfo.id == genreID)
                    nameArr[counter] = genreInfo.name;
            });
            counter++;
        });
        return nameArr; //use the existing genres arr
    }

    function convertActorsArrayToNameArray(actorInfoArr) {
        let nameArr = [];
        let counter = 0;
        actorInfoArr.forEach(actor => {
            if (counter >= 15)
                return nameArr;
            nameArr[counter++] = actor.name;
        });
        return nameArr;
    }

    // Pass data to hidden fields in the front-end
    function setSelectedMovieData(posterPath, title, tmdbId, releaseDate, runtime, description, genres, actors) {
        document.getElementById('selectedPosterPath').value = posterPath;
        document.getElementById('selectedTitle').value = title;
        document.getElementById('selectedTMDBId').value = tmdbId;
        document.getElementById('selectedReleaseDate').value = releaseDate;
        document.getElementById('selectedRuntime').value = runtime;
        document.getElementById('selectedDescription').value = description;
        document.getElementById('selectedGenres').value = genres.join(', '); // Convert genres array to comma-separated string
        document.getElementById('selectedActors').value = actors.join(', '); // Convert actors array to comma-separated string
    }


});