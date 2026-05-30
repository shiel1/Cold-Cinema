document.addEventListener("DOMContentLoaded", function () {
    const timetable = document.querySelector(".timetable-grid");

    if (timetable) {
        timetable.addEventListener("click", function (e) {
            const movieItem = e.target.closest(".movie-item");

            if (movieItem && timetable.contains(movieItem)) {
                const movieDay = movieItem.getAttribute("data-day");
                const movieTime = movieItem.getAttribute("data-time");

                if (movieDay && movieTime) {
                    removeMovieFromSchedule(movieDay, movieTime, movieItem);
                }
            }
        });
    }
});