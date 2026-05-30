function checkOverflow() {
    const titles = document.querySelectorAll('.movie-title');

    titles.forEach(title => {
        if (title.offsetWidth > 390) {
            // If the title's scroll width is greater than its container width, it's overflowing
            title.classList.add('scrolling-title'); // Add the animation class
        } else {
            title.classList.remove('scrolling-title'); // Remove animation if not overflowing
        }
    });
}

// Call checkOverflow after the page loads to ensure all titles are checked
document.addEventListener('DOMContentLoaded', checkOverflow);
