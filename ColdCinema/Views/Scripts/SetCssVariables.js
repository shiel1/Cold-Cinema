function updatePageColors(dominantColors) {
    // Assuming dominantColors is an array of extracted colors
    document.documentElement.style.setProperty('--bg-poster-color1', dominantColors[0]);
    document.documentElement.style.setProperty('--rating-bg-color', dominantColors[0]);
    document.documentElement.style.setProperty('--video-bg-color1', dominantColors[0]);
    document.documentElement.style.setProperty('--gallery-border-color1', dominantColors[0]);
    document.documentElement.style.setProperty('--bg-poster-color2', dominantColors[1]);
    document.documentElement.style.setProperty('--video-bg-color2', dominantColors[1]);
    document.documentElement.style.setProperty('--gallery-border-color2', dominantColors[1]);
    document.documentElement.style.setProperty('--bg-poster-color3', dominantColors[2]);
    document.documentElement.style.setProperty('--video-bg-color3', dominantColors[2]);
    document.documentElement.style.setProperty('--gallery-border-color3', dominantColors[2]);
}