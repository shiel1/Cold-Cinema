// Function to animate counting up/down the numbers with ease-in-out effect
function animateCounter(element, startValue, endValue, duration, isDecimal) {
    let startTime = null;
    const easeInOut = (t) => {
        // Ease-in-out function for smooth transition
        return t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t;
    };

    const step = (timestamp) => {
        if (!startTime) startTime = timestamp;
        const progress = (timestamp - startTime) / duration; // Calculate how far along the animation is
        const easedProgress = easeInOut(progress); // Apply easing function

        let currentValue;

        // Handling both increasing and decreasing animations
        if (startValue < endValue) {
            currentValue = startValue + (endValue - startValue) * easedProgress; // For increasing
        } else {
            currentValue = startValue - (startValue - endValue) * easedProgress; // For decreasing
        }

        // Set the value to display, rounding to 1 decimal place for ratings
        element.innerText = isDecimal ? currentValue.toFixed(1) : Math.round(currentValue);

        if (progress < 1) {
            requestAnimationFrame(step); // Continue animation until we reach the end
        } else {
            // Ensure the final value is set correctly
            element.innerText = isDecimal ? endValue.toFixed(1) : Math.round(endValue);
        }
    };

    requestAnimationFrame(step); // Start the animation
}

// Function to initialize the counters
function startCounters() {
    const movieCountElement = document.getElementById("MovieCount");
    const averageRatingElement = document.getElementById("AverageRate");
    const rankElement = document.getElementById("Rank");

    // Call the animation function on each element
    animateCounter(movieCountElement, 0, movieCount, 3000, false);
    animateCounter(averageRatingElement, 0, averageRating, 3000, true);
    animateCounter(rankElement, startRank, rank, 3000, false);
}

// Start the counters when the page is loaded
window.onload = startCounters;