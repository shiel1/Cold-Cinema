let scrollDirection = null;
let isScrolling = false;
const maxScrollSpeed = 12; // Max pixels per frame
const scrollThreshold = 150; // Pixels from the top or bottom edge to start scrolling

function initScroll(event, tmdbID) {
    event.dataTransfer.setData("tmdbID", tmdbID);
    document.addEventListener('dragover', handleDragOver);
    document.addEventListener('dragend', handleDragEnd);
}

function handleDragOver(event) {
    const mouseY = event.clientY;
    const windowHeight = window.innerHeight;

    if (mouseY < scrollThreshold) {
        scrollDirection = { direction: "up", speed: computeScrollSpeed(mouseY) };
        startScrolling();
    } else if (mouseY > windowHeight - scrollThreshold) {
        scrollDirection = { direction: "down", speed: computeScrollSpeed(windowHeight - mouseY) };
        startScrolling();
    } else {
        stopScrolling();
    }

    event.preventDefault();
}

function computeScrollSpeed(distanceFromEdge) {
    // Distance from edge mapped to scroll speed (closer = faster)
    const percentage = 1 - (distanceFromEdge / scrollThreshold);
    return Math.ceil(percentage * maxScrollSpeed);
}

function startScrolling() {
    if (!isScrolling) {
        isScrolling = true;
        requestAnimationFrame(performScroll);
    }
}

function performScroll() {
    if (!isScrolling || !scrollDirection) return;

    if (scrollDirection.direction === "up") {
        window.scrollBy(0, -scrollDirection.speed);
    } else if (scrollDirection.direction === "down") {
        window.scrollBy(0, scrollDirection.speed);
    }

    requestAnimationFrame(performScroll);
}

function stopScrolling() {
    isScrolling = false;
    scrollDirection = null;
}

function handleDragEnd(event) {
    stopScrolling();
    document.removeEventListener('dragover', handleDragOver);
    document.removeEventListener('dragend', handleDragEnd);
}
