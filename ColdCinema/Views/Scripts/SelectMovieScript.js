function checkScreening() {
    if (document.getElementById("SelectedScreening").value == "") {
        alert("You Must Select A Screening First!");
        return false;
    }
    return true;
}

function populateSection(days, movieSchedule) {
    document.addEventListener("DOMContentLoaded", function () {
        const container = document.getElementById("movieDaysContainer");
        const tabs = document.getElementById("dayTabs");

        function renderTabs() {
            days.forEach((day, idx) => {
                const tab = document.createElement("div");
                tab.classList.add("day-tab");
                tab.innerText = day;

                // Add "selected-date" to the first tab (Today)
                if (idx === 0) {
                    tab.classList.add("selected-date");
                }

                tab.onclick = () => {
                    document.querySelectorAll(".day-tab.selected-date").forEach(el => {
                        el.classList.remove("selected-date");
                    });

                    tab.classList.add("selected-date");
                    switchToDay(idx);
                };

                tabs.appendChild(tab);
            });
        }

        function renderDays() {
            for (let i = 0; i < days.length; i++) {
                const block = document.createElement("div");
                block.classList.add("day-block");

                const movies = movieSchedule[i] || [];
                movies.forEach(movie => {
                    const movieDiv = document.createElement("div");
                    movieDiv.classList.add("movie-block");
                    movieDiv.innerHTML = `<strong>${movie.title}</strong>`;

                    const timesDiv = document.createElement("div");
                    timesDiv.classList.add("screening-times");

                    movie.screenings.forEach(screening => {
                        const timeEl = document.createElement("div");
                        timeEl.classList.add("time-card");
                        timeEl.innerText = screening.time;

                        timeEl.onclick = () => {
                            // Remove class from any previously selected element
                            document.querySelectorAll(".time-card.selected-screening").forEach(el => {
                                el.classList.remove("selected-screening");
                            });

                            // Add class to the clicked element
                            timeEl.classList.add("selected-screening");

                            // Your existing handler
                            selectScreening(screening.id);
                        };

                        timesDiv.appendChild(timeEl);
                    });

                    movieDiv.appendChild(timesDiv);
                    block.appendChild(movieDiv);
                });

                container.appendChild(block);
            }
        }

        renderTabs();
        renderDays();


        function switchToDay(index) {
            container.style.transform = `translateX(-${index * 100}%)`;
        }

        function selectScreening(screeningID) {
            document.getElementById("SelectedScreening").value = screeningID;
            document.getElementById("BtnBuyTickets").style.display = "block";
        }
    });
}