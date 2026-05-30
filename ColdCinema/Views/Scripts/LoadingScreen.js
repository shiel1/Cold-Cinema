$(window).on("load", function () {
    document.getElementsByTagName("body")[0].style.overflow = "hidden";

    // Check if the page was loaded via a redirect, excluding reloads
    if (document.referrer && document.referrer !== window.location.href && performance.navigation.type !== 1) {
        $(".loader__container").css('display', 'flex');

        // Check for load duration
        const loadTime = window.performance.timing.loadEventEnd - window.performance.timing.navigationStart;

        // If page load time is less than a threshold (e.g., 600ms), wait for 600ms to simulate loading
        const delay = loadTime < 600 ? 600 : loadTime;

        // Apply a small delay only if needed
        sleep(delay).then(() => {
            $(".loader__container").fadeOut(400);
            sleep(410).then(() => {
                document.getElementsByTagName("body")[0].style.overflow = "auto";
            });
        });
    }
    else {
        document.getElementsByTagName("body")[0].style.overflow = "auto";
    }
});

// Sleep function remains the same
function sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}
