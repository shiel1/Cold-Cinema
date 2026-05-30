// drag and drop implementation using html5 dnd
let draggedMovie = null;
let movieDuration = 0;  // Store the dragged movie's duration
let movieImg = "";
let movieName = "";

function dragStart(e, movieId, duration, poster, name) {
    draggedMovie = movieId;
    movieDuration = duration;
    movieImg = poster;
    movieName = name;
    e.dataTransfer.effectAllowed = "move";
}

function allowDrop(e) {
    e.preventDefault();
}

// Function to check if the movie can fit in the selected time slot
function canScheduleMovie(day, time, duration) {
    const startTime = new Date(`${day}T${time}`);
    const endTime = new Date(startTime.getTime() + duration * 60000);

    const existingMovies = getMoviesForDay(day);

    for (const movie of existingMovies) {
        const movieStartTime = new Date(`${movie.day}T${movie.time}`);
        const movieEndTime = new Date(movieStartTime.getTime() + movie.duration * 60000);

        // Overlap condition: A starts before B ends AND A ends after B starts
        const isOverlapping = startTime < movieEndTime && endTime > movieStartTime;

        if (isOverlapping) {
            return false;
        }
    }

    return true;
}


// drop handler for a timetable cell
function dropMovie(e, day, time) {
    e.preventDefault();

    // Check if the cell is already occupied
    if (e.target.getAttribute("data-occupied") === "true") {
        alert("This slot is already occupied.");
        return;
    }

    // Check if the movie can be scheduled in the selected slot
    if (!canScheduleMovie(day, time, movieDuration)) {
        alert("Cannot schedule the movie due to a conflict with previous or next movie.");
        return;
    }

    // Insert a visual placeholder for the movie
    let cell = e.target;
    cell.innerHTML = `
                <div class="movie-item schedule-item"
                    data-movieid="${draggedMovie}"
                    data-day="${day}"
                    data-time="${time}">
                    <div class="movie-info">
                        <span class="movie-title">${movieName}</span>
                        <span class="movie-runtime">(${movieDuration} min)</span>
                    </div>
                </div>                                
            `;
    cell.setAttribute("data-occupied", "true");

    // Add click event to remove the movie from the schedule
    let movieItem = cell.querySelector(".movie-item");
    movieItem.addEventListener("click", function () {
        const movieDay = movieItem.getAttribute("data-day");
        const movieTime = movieItem.getAttribute("data-time");
        removeMovieFromSchedule(movieDay, movieTime, movieItem);
    });

    // Record the schedule info
    recordSchedule(day, time, draggedMovie, movieDuration);
}

function recordSchedule(day, time, movieId, duration) {
    let scheduleField = document.getElementById("scheduleData");
    let schedules = scheduleField.value ? JSON.parse(scheduleField.value) : [];
    schedules.push({ day: day, time: time, movieId: movieId, duration: duration });
    scheduleField.value = JSON.stringify(schedules);
}

function removeMovieFromSchedule(day, time, movieItem) {
    // Get the movieId from the clicked movie item
    let movieIdToRemove = movieItem.getAttribute("data-movieid");

    // Show confirmation dialog
    let confirmRemove = confirm("Are you sure you want to remove this movie?");
    if (!confirmRemove) {
        return; // Do nothing if user cancels
    }

    // Remove the movie from the visual table
    movieItem.parentElement.setAttribute("data-occupied", "false"); // Set the cell as unoccupied
    movieItem.parentElement.innerHTML = ''; // Remove the movie item div

    // Update the schedule data
    let scheduleField = document.getElementById("scheduleData");
    let schedules = scheduleField.value ? JSON.parse(scheduleField.value) : [];

    // Filter out the movie from the schedules using the movieId and day/time
    schedules = schedules.filter(schedule =>
        !(schedule.day === day && schedule.time === time && schedule.movieId == movieIdToRemove)
    );

    // Update the hidden schedule field
    scheduleField.value = JSON.stringify(schedules);
}


// Function to simulate retrieving movies scheduled for a given day
function getMoviesForDay(day) {
    const scheduleData = document.getElementById("scheduleData").value;
    const schedules = scheduleData ? JSON.parse(scheduleData) : [];
    return schedules.filter(record => record.day === day);
}
