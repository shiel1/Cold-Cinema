// Once the image is loaded, we can extract its colors
const img = document.getElementById('poster'); //background-poster
img.onload = function () {
    const colorThief = new ColorThief();

    // Use .getPalette() to get a palette of colors
    const palette = colorThief.getPalette(img);

    const saturated = getTopSaturatedColors(palette, 7);
    console.log('Saturated Colors:', saturated);

    var finalPalette = [rgbToHex(saturated[0][0], saturated[0][1], saturated[0][2]), rgbToHex(saturated[1][0], saturated[1][1], saturated[1][2]), rgbToHex(saturated[2][0], saturated[2][1], saturated[2][2])]
    console.log('Selected Colors:', finalPalette);
    updatePageColors(finalPalette);
    passColorsToStatistics(finalPalette[1]);
};


// For CORS compatibility: Ensure the image has the crossorigin attribute set
img.crossOrigin = 'anonymous'; // To prevent CORS issues


function getTopSaturatedColors(colors, n) {
    // Array to hold color objects with saturation values
    const colorsWithSaturation = colors.map(color => {
        const [r, g, b] = color;
        const [hue, saturation, lightness] = rgbToHsl(r, g, b);
        return { color, saturation }; // Store the color and its saturation
    });

    // Sort the colors based on their saturation (descending order)
    colorsWithSaturation.sort((a, b) => b.saturation - a.saturation);

    // Get the top 5 most saturated colors
    const topColors = colorsWithSaturation.slice(0, n).map(item => item.color);

    return topColors;
}


function rgbToHsl(r, g, b) {
    r /= 255;
    g /= 255;
    b /= 255;

    const max = Math.max(r, g, b);
    const min = Math.min(r, g, b);
    let h, s, l = (max + min) / 2;

    if (max === min) {
        h = s = 0; // achromatic
    } else {
        const d = max - min;
        s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
        switch (max) {
            case r:
                h = (g - b) / d + (g < b ? 6 : 0);
                break;
            case g:
                h = (b - r) / d + 2;
                break;
            case b:
                h = (r - g) / d + 4;
                break;
        }
        h /= 6;
    }

    return [h * 360, s * 100, l * 100]; // Return HSL as [hue, saturation, lightness]
}


function rgbToHex(red, green, blue) {
    // Ensure the values are within the valid RGB range (0 to 255)
    red = Math.max(0, Math.min(255, red));
    green = Math.max(0, Math.min(255, green));
    blue = Math.max(0, Math.min(255, blue));

    // Convert each value to a two-digit hexadecimal representation
    const redHex = red.toString(16).padStart(2, '0');
    const greenHex = green.toString(16).padStart(2, '0');
    const blueHex = blue.toString(16).padStart(2, '0');

    // Combine and return the final hexadecimal color
    return `#${redHex}${greenHex}${blueHex}`;
}